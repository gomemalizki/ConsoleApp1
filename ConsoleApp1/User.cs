using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApp1
{
    internal class User
    {
        public string Username { get; set; }
        public List<string> Friends
        {
            get; private set;
        }
        public User(string username)
        {
            Username = username;
            Friends = new List<string>();
        }

        public bool AddFriend(string friendName)
        {
            if (friendName.Length > 0 || !Friends.Contains(friendName)) {
                Friends.Add(friendName);
                Console.WriteLine(" friend added succesfuly" + (friendName));
                return true;
            }
            
                return false; 
        }

        public bool RemoveFriend(string friendName)
        {
            if (!Friends.Remove(friendName)) {
                return false;
            }
          
           
                Console.WriteLine($"Removed {friendName}");
                return true;
            
        }

        public void PrintFriends()
        {
            Console.WriteLine($"{this.Username}'s friends:");
            for (int i = 0; i < Friends.Count; i++)
            {
                Console.WriteLine(Friends[i]);
            }
        }

        public Dictionary<string, List<string>> GetFriendsOfFriends(Dictionary<string, User> network)
        {
            Dictionary<string, List<string>> friendsOfFriends = new Dictionary<string, List<string>>();
            for (int i = 0; i < Friends.Count; i++)
            {
                if (network.TryGetValue(Friends[i], out User user))
                {
                    friendsOfFriends.Add(Friends[i], user.Friends);
                }
            }
            return friendsOfFriends;
        }


    } }
