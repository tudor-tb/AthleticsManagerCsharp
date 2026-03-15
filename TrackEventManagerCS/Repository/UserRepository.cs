namespace TrackEventManagerCS.Repository;

using System;
using System.Collections.Generic;
using Microsoft.Data.Sqlite;
using log4net;
using TrackEventManagerCS.Domain;

public class UserRepository : IUserRepository
{
    private static readonly ILog log = LogManager.GetLogger(typeof(UserRepository));
    private readonly string _connectionString;

    public UserRepository(string connectionString)
    {
        _connectionString = connectionString;
    }

    public User FindByUsernameAndPassword(string username, string password)
    {
        log.Info($"Finding user by username: {username}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM users WHERE username = @user AND password = @pass";
        command.Parameters.AddWithValue("@user", username);
        command.Parameters.AddWithValue("@pass", password);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new User(reader["username"].ToString(), reader["password"].ToString())
            {
                Id = Convert.ToInt32(reader["id"])
            };
        }
        return null;
    }

    public void Add(User entity)
    {
        log.Info($"Adding user: {entity.Username}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO users (username, password) VALUES (@user, @pass)";
        command.Parameters.AddWithValue("@user", entity.Username);
        command.Parameters.AddWithValue("@pass", entity.Password);
        command.ExecuteNonQuery();
    }

    public void Update(User entity)
    {
        log.Info($"Updating user: {entity.Id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "UPDATE users SET username = @user, password = @pass WHERE id = @id";
        command.Parameters.AddWithValue("@user", entity.Username);
        command.Parameters.AddWithValue("@pass", entity.Password);
        command.Parameters.AddWithValue("@id", entity.Id);
        command.ExecuteNonQuery();
    }

    public void Delete(int id)
    {
        log.Info($"Deleting user: {id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM users WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);
        command.ExecuteNonQuery();
    }

    public User FindById(int id)
    {
        log.Info($"Finding user by id: {id}");
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM users WHERE id = @id";
        command.Parameters.AddWithValue("@id", id);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return new User(reader["username"].ToString(), reader["password"].ToString())
            {
                Id = Convert.ToInt32(reader["id"])
            };
        }
        return null;
    }

    public IEnumerable<User> FindAll()
    {
        log.Info("Finding all users");
        var users = new List<User>();
        using var connection = new SqliteConnection(_connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "SELECT * FROM users";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(new User(reader["username"].ToString(), reader["password"].ToString())
            {
                Id = Convert.ToInt32(reader["id"])
            });
        }
        return users;
    }
}