using CollaborateAPI.DTOs;
using CollaborateAPI.Models;
using Neo4jClient;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace CollaborateAPI
{
    public class DatabaseAccess
    {
        private static DatabaseAccess _instance;
        private static GraphClient client;
        private DatabaseAccess() 
        {
            client = new GraphClient(new Uri("http://localhost:7474/"), "neo4j", "testdatabase1");
            client.ConnectAsync().Wait();
        }

        public static DatabaseAccess Instance
        {
            get {
                if (_instance == null)
                {
                    _instance = new DatabaseAccess();
                }
                return _instance; 
            }
        }

        private static string Hash(string password)
        {
            var bytes = Encoding.UTF8.GetBytes(password);
            
            SHA512 sHA = SHA512.Create();
            var encoded = sHA.ComputeHash(bytes);
            return Convert.ToBase64String(encoded);
        }
        #region User
        public async Task<bool> Register(UserDTO user)
        {
            User userModel = new User
            {
                Username = user.Username,
                Password = Hash(user.Password),
                Email = user.Email,
                FirstName = user.FirstName,
                LastName = user.LastName,
                IsArchived = user.IsArchived,

                CreationDate = DateTime.Now,
                Description = user.Description,
                IsPublic = user.IsPublic,
                IsRecommendable = user.IsRecommendable,
                Role = "User"
            };

            ReportIssue(user.Username, new IssueDTO
            {
                Subject = "New user was registered!",
                Content = user.Description,
                IsUrgent = false,
                Source = user.Username
            });

            var query = client.Cypher.Create("(n:User $newUser)")
                .WithParam("newUser", userModel)
                .Return<User>("n");
            var result = await query.ResultsAsync;
            
            return result.GetEnumerator().MoveNext();
        }

        public async Task<User> Login(LoginDTO loginDto)
        {
            User validUser = string.IsNullOrEmpty(loginDto.Email) ? await GetWithUsername(loginDto.Username) : await GetWithEmail(loginDto.Email);

            if (validUser != null)
            {
                if (Hash(loginDto.Password) == validUser.Password)
                {
                    validUser.Password = "";
                    return validUser;
                }
                else return null;
            }
            else return null;
        }

        public async Task<List<UserDTO>> SearchUsers(string keywords, string [] tags, bool includePrivate)
        {
            bool[] boolList = { true, !includePrivate };
            /*bool[] boolList = { false, includePrivate };
            var query = await client.Cypher.Match("(u:User)-[r:WORKS_ON]->(p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.IsPrivate in $paramBoolL")
                .WithParam("paramBoolL", boolList)*/
            string[] keywordList = keywords.Split("+");
            string regexQuery = "user.Username =~ '(?i).*";
            foreach (string keyword in keywordList)
            {
                regexQuery += keyword + ".*";
            }
            regexQuery += "'";
            var query = client.Cypher.Match("(user:User)--(tag:Tag)")
                .Where("tag.TagName IN $paramTags")
                .WithParam("paramTags", tags)
                .OrWhere(regexQuery)
                .AndWhere("user.IsPublic IN $paramBoolL")
                .WithParam("paramBoolL", boolList)
                .Return((user) => new
                {
                    project = user.As<UserDTO>(),
                    frequency = user.Count()
                })
                .OrderByDescending("frequency").Limit(20);
            var list = new List<UserDTO>();
            var result = await query.ResultsAsync;
            foreach (var item in result)
            {
                list.Add(item.project);
            }
            return list;
        }

        public async Task<bool> UpdatePassword(string username, string password)
        {
            var query = client.Cypher.Match("(n:User)")
                .Where("n.Username = $param")
                .WithParam("param", username)
                .Set("n.Password = $paramPassword")
                .WithParam("paramPassword", Hash(password)).ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> DeleteAccount(string username)
        {
            var query = client.Cypher.Match("n:User")
                .Where("n.Username = $param")
                .WithParam("param", username)
                .DetachDelete("n")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<User> EditUser(string oldUsername, User newUserInfo)
        {
            //ovde treba da se dodaju ostali propertiji
            var result = await client.Cypher.Match("(n:User)")
                .Where("n.Username = $param")
                .WithParam("param", oldUsername)
                .Set("n.Username = $paramUsername")
                .WithParam("paramUsername", newUserInfo.Username)
                .Set("n.Email = $paramEmail")
                .WithParam("paramEmail", newUserInfo.Email)
                .Set("n.IsArchived = $paramIsArch")
                .WithParam("paramIsArch", newUserInfo.IsArchived)
                .Set("n.Description = $paramDescription")
                .WithParam("paramDescription", newUserInfo.Description)
                .Set("n.FirstName = $paramFN")
                .WithParam("paramFN", newUserInfo.FirstName)
                .Set("n.LastName = $paramLN")
                .WithParam("paramLN", newUserInfo.LastName)
                .Set("n.IsPublic = $paramIP")
                .WithParam("paramIP", newUserInfo.IsPublic)
                .Set("n.IsRecommendable = $paramIR")
                .WithParam("paramIR", newUserInfo.IsRecommendable)
                .Return<User>("n").ResultsAsync;

            
            return result.FirstOrDefault();
        }

        public async Task<bool> Follow(string followerUsername, string followedUsername)
        {
            var query = client.Cypher.Match("(follower:User), (followed:User)")
                .Where("follower.Username = $followerUsername")
                .WithParam("followerUsername", followerUsername)
                .AndWhere("followed.Username = $followedUsername")
                .WithParam("followedUsername", followedUsername)
                .Create("(follower)-[r:FOLLOWS]->(followed)")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> Unfollow(string followerUsername, string followedUsername)
        {
            var query = client.Cypher.Match("(follower:User)-[r:FOLLOWS]->(followed:User)")
                .Where("follower.Username = $followerUsername")
                .WithParam("followerUsername", followerUsername)
                .AndWhere("followed.Username = $followedUsername")
                .WithParam("followedUsername", followedUsername)
                .Delete("r")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<User> GetWithUsername(string username)
        {
            var item = await client.Cypher.Match("(n:User)")
                .Where("n.Username = $userna")
                .WithParam("userna", username)
                .Return<User>("n")
                .Limit(1)
                .ResultsAsync;

            User user = null;
            foreach (User u in item)
            {
                user = u;
            }
            return user;
        }

        public async Task<User> GetWithEmail(string email)
        {
            var item = await client.Cypher.Match("(n:User)")
                .Where("n.Email = $param")
                .WithParam("param", email)
                .Return<User>("n")
                .ResultsAsync;

            User user = null;
            foreach (User u in item)
            {
                user = u;
            }
            return user;
        }

        public async Task<bool> DoesUsernameAlreadyExist(string username)
        {
            var items = client.Cypher.Match("(n:User)")
                .Where("n.Username = $param")
                .WithParam("param", username)
                .Return<User>("n")
                .ResultsAsync;

            await items;
            return ((List<User>)items.Result).Count > 0;
        }

        public async Task<bool> DoesEmailAlreadyExist(string email)
        {
            var items = client.Cypher.Match("(n:User)")
                .Where("n.Email = $param")
                .WithParam("param", email)
                .Return<User>("n")
                .ResultsAsync;

            await items;
            return ((List<User>)items.Result).Count > 0;
        }
        
        public async Task<IEnumerable<UserDTO>> GetUserFollowers(string username)
        {
            return await client.Cypher
                .Match("(follower:User)-[r:FOLLOWS]->(user:User)")
                .Where("user.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .Return<UserDTO>("follower").ResultsAsync;
        }

        public async Task<IEnumerable<UserDTO>> GetUserFollowing(string username)
        {
            return await client.Cypher.Match("(user:User)-[r:FOLLOWS]->(followed:User)")
                .Where("user.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .Return<UserDTO>("followed").ResultsAsync;
            //.Return((followed) => new UserDTO
            //{
            //    Username = followed.As<User>().Username,
            //    Password = "",
            //    Email = followed.As<User>().Email,
            //    FirstName = followed.As<User>().FirstName,
            //    LastName = followed.As<User>().LastName,
            //    IsArchived = followed.As<User>().IsArchived,
            //    CreationDate = followed.As<User>().CreationDate,
            //    Description = followed.As<User>().Description,
            //    IsPublic = followed.As<User>().IsPublic,
            //    Role = followed.As<User>().Role
            //}).ResultsAsync;
        }

        public async Task<IEnumerable<UserDTO>> GetProjectMembers(string projectId)
        {
            return await client.Cypher.Match("(u:User)-[r:WORKS_ON]->(p:Project)")
                .Where("p.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Return((u) => new UserDTO
                {
                    Username = u.As<User>().Username,
                    Email = u.As<User>().Email,
                    FirstName = u.As<User>().FirstName,
                    LastName = u.As<User>().LastName,
                    IsArchived = u.As<User>().IsArchived,
                    CreationDate = u.As<User>().CreationDate,
                    Description = u.As<User>().Description,
                    IsPublic = u.As<User>().IsPublic,
                    Role = u.As<User>().Role
                }).ResultsAsync;
        }
        
        public async Task<string> RoleOnProject(string username, string projectId)
        {
            var query = await client.Cypher.Match("(u:User)-[r:WORKS_ON]->(p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramId")
                .WithParam("paramId", projectId)
                .Return<string>("r.Role")
                .Limit(1)
                .ResultsAsync;
            var enumerator = query.GetEnumerator();
            if (enumerator.MoveNext())
            {
                return enumerator.Current;
            }
            else return "";
        }

        public async Task<bool> PromoteToAdmin(string username)
        {
            var query = client.Cypher.Match("(n:User)")
                .Where("n.Username = $param")
                .WithParam("param", username)
                .Set("n.Role = $param")
                .WithParam("param", "Administrator")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> ReportIssue(string username, IssueDTO issue)
        {
            issue.Id = Guid.NewGuid().ToString();
            issue.Timestamp = DateTime.Now;
            var query = client.Cypher.Match("(u:User)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .Create("(u)-[:RAISED]->(i:Issue $paramIssue)")
                .WithParam("paramIssue", issue)
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<List<IssueDTO>> GetIssues()
        {
            var query = client.Cypher.Match("(i:Issue)")
                .Return<IssueDTO>("i")
                .OrderBy("i.Timestamp");
            var result = await query.ResultsAsync;
            return result.ToList();
        }

        public async Task<List<UserDTO>> ReccomendToProject(string projectId)
        {
            var query = client.Cypher.Match("(p:Project)-[:IS_TAGGED]->(t:Tag)<-[:IS_TAGGED]-(user:User)")
                .Return((user) => new
                {
                    user = user.As<User>(),
                    frequency = user.Count()
                })
                .OrderByDescending("frequency")
                .Limit(10);
            var result = await query.ResultsAsync;
            List<UserDTO> userDTOs = new List<UserDTO>();
            foreach (var item in result)
            {
                userDTOs.Add(new UserDTO
                {
                    Username = item.user.Username,
                    Password = "",
                    Email = item.user.Email,
                    FirstName = item.user.FirstName,
                    LastName = item.user.LastName,
                    IsArchived = item.user.IsArchived,
                    CreationDate = item.user.CreationDate,
                    Description = item.user.Description,
                    IsPublic = item.user.IsPublic,
                    Role = item.user.Role
                });
            }
            return userDTOs;
        }
        
        #endregion

        #region Project
        public async Task<IEnumerable<Project>> GetPublicProjects()
        {
            return await client.Cypher.Match("(p:Project)")
                .Where("p.IsPrivate = false")
                .Return<Project>("p")
                .Limit(20)
                .ResultsAsync;
            
        }
        public async Task<string> CreateProject(Project project, string username)
        {
            project.Id = Guid.NewGuid().ToString();
            var query = client.Cypher.Match("(u:User)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .Create("(u)-[r:WORKS_ON {Role:'leader'}]->(p:Project $newProject)")
                .WithParam("newProject", project);
            ReportIssue(username, new IssueDTO
            {
                Subject = "New project was created!",
                Content = project.ProjectName + " project was created by user " + username + "!",
                IsUrgent = false,
                Source = username
            });
            await query.ExecuteWithoutResultsAsync();

            return project.Id;
        }

        public async Task<bool> DeleteProject(string projectId)
        {
            var query = client.Cypher.Match("(project:Project)-[:SUBQUEST|HAS_COMMENT*]->(node)")
                .Where("project.Id = $paramId")
                .WithParam("paramId", projectId)
                .DetachDelete("project, node")
                .ExecuteWithoutResultsAsync();
            await query;

            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> EditProject(Project project)
        {
            var query = client.Cypher.Match("(project:Project)")
                .Where("project.Id = $projId")
                .WithParam("projId", project.Id)
                .Set("project.ProjectName = $paramProjName")
                .WithParam("paramProjName", project.ProjectName)
                .Set("project.Description = $paramDescription")
                .WithParam("paramDescription", project.Description)
                .Set("project.IsArchived = $paramIsArch")
                .WithParam("paramIsArch", project.IsArchived)
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<Project> GetProject(string projectId)
        {
            var query = client.Cypher.Match("(project:Project)")
                .Where("project.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Return<Project>("project")
                .Limit(1)
                .ResultsAsync;
            await query;
            IEnumerator<Project> enumerator = query.Result.GetEnumerator();
            enumerator.MoveNext();
            return enumerator.Current;
        }

        public async Task<List<ProjectDTO>> GetUserProjects(string username, bool includePrivate)
        {
            bool[] boolList = { false, includePrivate };

            var query = await client.Cypher.Match("(u:User)-[r:WORKS_ON]->(p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.IsPrivate in $paramBoolL")
                .WithParam("paramBoolL", boolList)
                .Return<ProjectDTO>((p, r) => new ProjectDTO
                {
                    Id = p.As<Project>().Id,
                    ProjectName = p.As<Project>().ProjectName,
                    Description = p.As<Project>().Description,
                    IsArchived = p.As<Project>().IsArchived,
                    IsCompleted = p.As<Project>().IsCompleted,
                    IsPrivate = p.As<Project>().IsPrivate,
                    MemberLimit = p.As<Project>().MemberLimit,
                    DateCreated = p.As<Project>().DateCreated,
                    Role = r.As<WorksOn>().Role
                })
                .ResultsAsync;

            return (List<ProjectDTO>)query;
        }

        public async Task<bool> ChangeProjectLeader(string newLeaderUsername, string projectId)
        {
            var query = client.Cypher.Match("(u:User)-[r:WORKS_ON]->(p:Project)<-[rel:WORKS_ON]-(newL:User)")
                .Where("p.Id = $projectId")
                .WithParam("projectId", projectId)
                .AndWhere("r.Role = 'leader'")
                .AndWhere("newL.Username = $paramUsername")
                .WithParam("paramUsername", newLeaderUsername)
                .Set("r.Role = 'member'")
                .Set("rel.Role = 'leader'").ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> LeaveProject(string memberUsername, string projectId)
        {
            var query = client.Cypher.Match("(u:User)-[r:WORKS_ON]->(p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", memberUsername)
                .AndWhere("p.Id = $paramProjectId")
                .WithParam("paramProjectId", projectId)
                .Delete("r")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> BanUserFromProject(string username, string projectId)
        {
            var queryKickFromProject = client.Cypher.Match("(u:User)-[r:WORKS_ON {Role:'member'}]->(p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramProjectId")
                .WithParam("paramProjectId", projectId)
                .Delete("r")
                .ExecuteWithoutResultsAsync();

            var query = client.Cypher.Match("(u:User), (p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Merge("(u)-[:IS_BANNED]->(p)")
                .ExecuteWithoutResultsAsync();
            await queryKickFromProject;
            await query;
            return query.IsCompletedSuccessfully && queryKickFromProject.IsCompletedSuccessfully;
        }

        public async Task<bool> UnbanUserFromProject(string username, string projectId)
        {
            var query = client.Cypher.Match("(u:User)-[rel:IS_BANNED]->(p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Delete("rel").ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        //TODO:mozda dodaj timestamp, jer ce da budu kao notifikacije
        //sledece 4 called by user
        public async Task<bool> RequestToJoinProject(string username, string projectId)
        {
            var query = client.Cypher.Match("(u:User), (p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Merge("(u)-[:REQUEST]->(p)")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> CancelRequestToJoin(string username, string projectId)
        {
            var query = client.Cypher.Match("(p:Project)<-[rel:REQUEST]-(u:User)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Delete("rel")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> ReplyToInvite(string username, string projectId, bool response)
        {
            Task query;
            if (response)
            {
                query = client.Cypher.Match("(p:Project)<-[rel:IS_INVITED]-(u:User)")
                    .Where("u.Username = $paramUsername")
                    .WithParam("paramUsername", username)
                    .AndWhere("p.Id = $paramProjId")
                    .WithParam("paramProjId", projectId)
                    .Delete("rel")
                    .Merge("(p)<-[:WORKS_ON {Role: 'member'}]-(u)")
                    .ExecuteWithoutResultsAsync();
            }
            else
            {
                query = client.Cypher.Match("(p:Project)<-[rel:IS_INVITED]-(u:User)")
                    .Where("u.Username = $paramUsername")
                    .WithParam("paramUsername", username)
                    .AndWhere("p.Id = $paramProjId")
                    .WithParam("paramProjId", projectId)
                    .Delete("rel")
                    .ExecuteWithoutResultsAsync();
            }

            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<IEnumerable<InviteDTO>> GetInvitesForProjects(string username)
        {
            var query = await client.Cypher.Match("(u:User)-[:IS_INVITED]->(p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .Return((u, p) => new InviteDTO
                {
                    Username = u.As<User>().Username,
                    ProjectId = u.As<Project>().Id
                })
                .ResultsAsync;

            return query;
        }
        //sleece 4 su za project leadera
        public async Task<bool> InviteToJoinProject(string username, string projectId)
        {
            var query = client.Cypher.Match("(u:User), (p:Project)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Merge("(u)-[:IS_INVITED]->(p)")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> CancelInviteToJoin(string username, string projectId)
        {
            var query = client.Cypher.Match("(p:Project)<-[rel:IS_INVITED]-(u:User)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Delete("rel")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> ReplyToRequest(string username, string projectId, bool response)
        {
            Task query;
            if (response)
            {
                query = client.Cypher.Match("(p:Project)<-[rel:REQUEST]-(u:User)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Delete("rel")
                .Merge("(p)<-[:WORKS_ON {Role: 'member'}]-(u)")
                .ExecuteWithoutResultsAsync();
            }
            else
            {
                query = client.Cypher.Match("(p:Project)<-[rel:REQUEST]-(u:User)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("p.Id = $paramProjId")
                .WithParam("paramProjId", projectId)
                .Delete("rel")
                .ExecuteWithoutResultsAsync();
            }

            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<IEnumerable<RequestDTO>> GetRequestsForProject(string projectId)
        {
            var query = await client.Cypher.Match("(u:User)-[:REQUEST]->(p:Project)")
                .Where("p.Id = $paramId")
                .WithParam("paramId", projectId)
                .Return((u, p) => new RequestDTO
                {
                    Username = u.As<User>().Username,
                    ProjectId = u.As<Project>().Id
                })
                .ResultsAsync;
            foreach(var item in query)
            {
                item.ProjectId = projectId;
            }
            return query;
        }

        public async Task<IEnumerable<Project>> SearchProjects(string keywords, string[] tags, bool includePrivate)
        {
            bool[] boolList = { false, includePrivate };
            
            string[] keywordList = keywords.Split("+");
            string regexQuery = "project.ProjectName =~ '(?i).*";
            foreach (string keyword in keywordList)
            {
                regexQuery += keyword + ".*";
            }
            regexQuery += "'";
            var query = client.Cypher.Match("(project:Project)--(tag:Tag)")
                .Where("tag.TagName IN $paramTags")
                .WithParam("paramTags", tags)
                .OrWhere(regexQuery)
                .AndWhere("project.IsPrivate IN $paramBoolL")
                .WithParam("paramBoolL", boolList)
                .Return((project) => new
                {
                    project = project.As<Project>(),
                    frequency = project.Count()
                })
                .OrderByDescending("frequency").Limit(20);
            var list = new List<Project>();
            var result = await query.ResultsAsync;
            foreach (var item in result)
            {
                list.Add(item.project);
            }
            return list;
        }
        #endregion

        #region Quest
        public async Task<Quest> AddQuest(Quest task, string parentId)
        {
            var questModel = new QuestModel
            {
                Id = task.Id,
                Title = task.Title,
                Description = task.Description,
                IsCompleted = task.IsCompleted,
                HasSubtasks = false,
                DateCreated = task.DateCreated
            };

            var query = client.Cypher.Match("(n)")
                .Where("n.Id = $paramId")
                .WithParam("paramId", parentId)
                .Set("n.HasSubtasks = true")
                .Create("(n)-[:SUBQUEST]->(q:Quest $paramQuest)")
                .WithParam("paramQuest", questModel);

            await query.ExecuteWithoutResultsAsync();

            return task;
        }

        public async Task<bool> EditQuest(Quest task)
        {
            var query = client.Cypher.Match("(n:Quest)")
                .Where("n.Id = $paramId")
                .WithParam("paramId", task.Id)
                .Set("n = $paramQuest")
                .WithParam("paramQuest", task);

            var result = query.ExecuteWithoutResultsAsync();
            await result;

            return result.IsCompletedSuccessfully;
        }

        public async Task<bool> ChangeQuestStatus(string questId, bool status)
        {
            var query = client.Cypher.Match("(n:Quest)")
                .Where("n.Id = $paramId")
                .WithParam("paramId", questId)
                .Set("n.IsCompleted = $paramQuest")
                .WithParam("paramQuest", status)
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<Quest> GetQuest(string questId)
        {
            var query = client.Cypher.Match("(n:Quest)")
                .Where("n.Id = $paramId")
                .WithParam("paramId", questId)
                .Return<Quest>("n")
                .Limit(1);
            var result = await query.ResultsAsync;
            var enumerable = result.GetEnumerator();
            if(enumerable.MoveNext())
            {
                return enumerable.Current;
            }
            return null;
        }

        public async Task<bool> DeleteQuest(string questId)
        {
            //check if parent has any more subquests, if not HasSubquest = false
            var query = client.Cypher.Match("(parent)-[:SUBQUEST]->(quest:Quest)-[:SUBQUEST|HAS_COMMENT*]->(node)")
                .Where("quest.Id = $paramId")
                .WithParam("paramId", questId)
                .DetachDelete("quest, node")
                .ExecuteWithoutResultsAsync();
            //var queryNoChildren = client.Cypher.Match("(node:Quest)")
            //    .Where("not (node)-[:SUBQUEST]->(:Quest)")
            //    .Set("node.HasSubtasks = false")
            //    .ExecuteWithoutResultsAsync();
            await query;
            //await queryNoChildren;

            return query.IsCompletedSuccessfully;
        }

        public async Task<IEnumerable<Quest>> GetSubQuests(string parentId)
        {
            var query = client.Cypher.Match("(n)-[:SUBQUEST]->(q:Quest)")
                .Where("n.Id = $paramId")
                .WithParam("paramId", parentId)
                .Return<Quest>("q")
                .OrderByDescending("q.DateCreated");

            var result = await query.ResultsAsync;

            foreach(var item in result)
            {
                var querySubtasks = client.Cypher.Match("(n)-[:SUBQUEST]->(q:Quest)")
                    .Where("n.Id = $paramId")
                    .WithParam("paramId", item.Id)
                    .Return<Quest>("q")
                    .OrderByDescending("q.DateCreated");
                item.Children = querySubtasks.ResultsAsync.Result.ToList<Quest>();
            }

            return result;
            
        }

        public async Task<Comment> AddComment(string taskId, string username, Comment comment)
        {
            var getLastId = await client.Cypher.Match("(q:Quest)-[:HAS_COMMENT]->(c:Comment)")
                .Where("q.Id = $paramId")
                .WithParam("paramId", taskId)
                .Return<int>("c.Id")
                .OrderByDescending("c.Id")
                .Limit(1).ResultsAsync;
            var enumerator = getLastId.GetEnumerator();
            if (enumerator.MoveNext())
            {
                comment.Id = enumerator.Current + 1;
            }
            else
            {
                comment.Id = 0;
            }

            comment.Timestamp = DateTime.Now;
            var query = client.Cypher.Match("(q:Quest), (u:User)")
                .Where("q.Id = $paramId")
                .WithParam("paramId", taskId)
                .AndWhere("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .Create("(u)-[:COMMENTED]->(c:Comment $paramComment)<-[:HAS_COMMENT]-(q)")
                .WithParam("paramComment", comment);

            var result = query.ExecuteWithoutResultsAsync();
            result.Wait();

            return comment;
        }

        public async Task<bool> EditComment(string taskId, Comment comment)
        {
            var query = client.Cypher.Match("(q:Quest)-[:HAS_COMMENT]->(c:Comment)")
                .Where("q.Id = $paramId")
                .WithParam("paramId", taskId)
                .AndWhere("c.Id = $commentId")
                .WithParam("commentId", comment.Id)
                .Set("c = $paramComment")
                .WithParam("paramComment", comment)
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<IEnumerable<Comment>> GetComments(string taskId)
        {
            var query = client.Cypher.Match("(q:Quest)-[:HAS_COMMENT]->(c:Comment)")
                .Where("q.Id = $paramId")
                .WithParam("paramId", taskId)
                .Return<Comment>("c")
                .OrderBy("c.Timestamp");

            return await query.ResultsAsync;
        }

        public async Task<bool> DeleteComment(string taskId, int commentId)
        {
            var query = client.Cypher.Match("(c:Comment)<-[r2:HAS_COMMENT]-(q:Quest)")
                .Where("q.Id = $paramId")
                .WithParam("paramId", taskId)
                .AndWhere("c.Id = $paramCommentId")
                .WithParam("paramCommentId", commentId)
                .DetachDelete("c");

            var result = query.ExecuteWithoutResultsAsync();
            await result;

            return result.IsCompletedSuccessfully;
        }

        #endregion

        #region Tag
        public async Task<bool> AddTag(Tag tag)
        {
            var query = client.Cypher.Create("(n:Tag $newTag)")
                  .WithParam("newTag", tag)
                  .Return<Tag>("n");

            var result = await query.ResultsAsync;
            Console.WriteLine("Test");
            return true;
        }
       
        public async Task<bool> DeleteTag(string tagName)
        {
            var query = client.Cypher.Match("n:Tag")
                .Where("n.TagName = $param")
                .WithParam("param", tagName)
                .DetachDelete("n")
                .ExecuteWithoutResultsAsync();
            await query;
            return query.IsCompletedSuccessfully;
        }

        public async Task<bool> EditTag(string oldTag, Tag newTag)
        {
            var query = client.Cypher.Match("(tag:Tag)")
                .Where("tag.TagName = $paramTagName")
                .WithParam("paramTagName", oldTag)
                .Set("tag.TagName = $paramNewName")
                .WithParam("paramNewName", newTag.TagName);
            var result = query.ExecuteWithoutResultsAsync();
            await result;
            return result.IsCompletedSuccessfully;
        }
        
        public async Task<IEnumerable<Tag>> GetAllTags()
        {
            var query = client.Cypher.Match("(tag:Tag)")
                .Return<Tag>("tag");
            
            return await query.ResultsAsync;
        }

        public async Task<bool> UpdateUserTags(string username, string [] tags)
        {
            await client.Cypher.Match("(u:User)-[rel:IS_TAGGED]->(t:Tag)")
                .Where("u.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .Delete("rel").ExecuteWithoutResultsAsync();
            var result = await AddTagsToUser(username, tags);
            return result;
        }

        public async Task<bool> UpdateTagsProject(string projectId, string [] tags)
        {
            await client.Cypher.Match("(p:Project)-[rel:IS_TAGGED]->(t:Tag)")
                .Where("p.Id = $projectId")
                .WithParam("projectId", projectId)
                .Delete("rel").ExecuteWithoutResultsAsync();
            var result = await AddTagsToProject(projectId, tags);
            return result;
        }
        public async Task<bool> AddTagsToUser(string username, string [] tags)
        {
            var query = client.Cypher.Match("(user:User), (tag:Tag)")
                .Where("user.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("tag.TagName IN $paramTags")
                .WithParam("paramTags", tags)
                .Create("(user)-[:IS_TAGGED]->(tag)");
            var result = query.ExecuteWithoutResultsAsync();
            await result;

            return result.IsCompletedSuccessfully;
        }

        public async Task<bool> RemoveTagsFromUser(string username, string [] tags)
        {
            var query = client.Cypher.Match("(user:User)-[rel:IS_TAGGED]->(tag:Tag)")
                .Where("user.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .AndWhere("tag.TagName IN $paramTags")
                .WithParam("paramTags", tags)
                .Delete("rel");
            var result = query.ExecuteWithoutResultsAsync();
            await result;

            return result.IsCompletedSuccessfully;
        }

        public async Task<bool> AddTagsToProject(string projectId, string [] tags)
        {
            var query = client.Cypher.Match("(project:Project), (tag:Tag)")
                .Where("project.Id = $paramId")
                .WithParam("paramId", projectId)
                .AndWhere("tag.TagName IN $paramTags")
                .WithParam("paramTags", tags)
                .Create("(project)-[:IS_TAGGED]->(tag)");
            
            var result = query.ExecuteWithoutResultsAsync();
            await result;

            return result.IsCompletedSuccessfully;
        }

        public async Task<bool> RemoveTagsFromProject(string projectId, string [] tags)
        {
            var query = client.Cypher.Match("(project:Project)-[rel:IS_TAGGED]->(tag:Tag)")
                .Where("project.Id = $paramId")
                .WithParam("paramId", projectId)
                .AndWhere("tag.TagName IN $paramTags")
                .WithParam("paramTags", tags)
                .Delete("rel");
            var result = query.ExecuteWithoutResultsAsync();
            await result;

            return result.IsCompletedSuccessfully;
        }

        //get tags for project
        public async Task<IEnumerable<Tag>> GetProjectTags(string projectId)
        {
            return await client.Cypher.Match("(project:Project)-[rel:IS_TAGGED]->(tag:Tag)")
                .Where("project.Id = $param")
                .WithParam("param", projectId)
                .Return<Tag>("tag").ResultsAsync;
        }
        //get tags for user
        public async Task<IEnumerable<Tag>> GetUserTags(string username)
        {
            return await client.Cypher.Match("(user:User)-[rel:IS_TAGGED]->(tag:Tag)")
                .Where("user.Username = $paramUsername")
                .WithParam("paramUsername", username)
                .Return<Tag>("tag").ResultsAsync;
        }
        #endregion

        #region Chat
        public async Task<bool> SendMessage(string chatId, Message message)
        {

            var query = client.Cypher.Match("(chat:Chat {Id: $chatId})")
                .WithParam("chatId", chatId)
                .Create("(message: Message $mess)-[:SENT_TO]->(chat)")
                .WithParam("mess", message);
            await query.ExecuteWithoutResultsAsync();
            return true;
        }

        public async Task<IEnumerable<Message>> GetMessages(string chatId)
        {
            return await client.Cypher.Match("(chat:Chat)<-[:SENT_TO]-(message:Message)")
                .Return<Message>("message").ResultsAsync;
        }
        #endregion
    }
}
