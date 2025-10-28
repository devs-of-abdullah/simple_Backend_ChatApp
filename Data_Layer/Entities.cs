
namespace Data_Layer.Entities
{      
    public class User
        {
            public int Id { get; set; }

            public string Username { get; set; } = null!;
            public string Email { get; set; } = null!;
            public string PasswordHash { get; set; } = null!;
             public string Icon { get; set; } = null!;

            public ICollection<GroupUser> GroupUsers { get; set; } = new List<GroupUser>();
            public ICollection<Message> MessagesSent { get; set; } = new List<Message>();
            public ICollection<PrivateMessage> PrivateMessagesSent { get; set; } = new List<PrivateMessage>();
            public ICollection<PrivateMessage> PrivateMessagesReceived { get; set; } = new List<PrivateMessage>();
        }

        
        public class ChatGroup
        {
            public int Id { get; set; }
            public string Name { get; set; } = null!; 

            public ICollection<GroupUser> GroupUsers { get; set; } = new List<GroupUser>();
            public ICollection<Message> Messages { get; set; } = new List<Message>();
        }

        public class GroupUser
        {
            public int UserId { get; set; }
            public User User { get; set; } = null!;

            public int GroupId { get; set; }
            public ChatGroup Group { get; set; } = null!;
        }

        public class Message 
        {
            public int Id { get; set; }
            public string Text { get; set; } = null!;
            public DateTime SentAt { get; set; }

            public int SenderId { get; set; }
            public User Sender { get; set; } = null!;

            public int GroupId { get; set; }
            public ChatGroup Group { get; set; } = null!;
        }

       
        public class PrivateMessage
        {
            public int Id { get; set; }
            public string Text { get; set; } = null!;
            public DateTime SentAt { get; set; }

            public int SenderId { get; set; }
            public User Sender { get; set; } = null!;

            public int ReceiverId { get; set; }
            public User Receiver { get; set; } = null!;
        }
    }


