using System;
using Xunit;
using UserManagementApp; // S?a l?i ?úng tên namespace

public class UserManagerTests
{
    [Fact]
    public void Register_ShouldReturnTrue_ForNewUser()
    {
        var userManager = new UserManager();
        var result = userManager.Register("testUser", "password123");
        Assert.True(result);
    }

    [Fact]
    public void Register_ShouldReturnFalse_ForDuplicateUsername()
    {
        var userManager = new UserManager();
        userManager.Register("testUser", "password123");
        var result = userManager.Register("testUser", "anotherPassword");
        Assert.False(result);
    }

    [Fact]
    public void Register_ShouldThrowException_ForEmptyUsernameOrPassword()
    {
        var userManager = new UserManager();
        Assert.Throws<ArgumentException>(() => userManager.Register("", "password123"));
        Assert.Throws<ArgumentException>(() => userManager.Register("testUser", ""));
    }

    [Fact]
    public void Login_ShouldReturnTrue_ForValidCredentials()
    {
        var userManager = new UserManager();
        userManager.Register("testUser", "password123");
        var result = userManager.Login("testUser", "password123");
        Assert.True(result);
    }

    [Fact]
    public void Login_ShouldReturnFalse_ForInvalidCredentials()
    {
        var userManager = new UserManager();
        userManager.Register("testUser", "password123");
        var result = userManager.Login("testUser", "wrongPassword");
        Assert.False(result);
    }

    [Fact]
    public void Register_ShouldHandleCaseSensitivity_ForUsername()
    {
        var userManager = new UserManager();
        userManager.Register("testUser", "password123");
        var result = userManager.Register("TestUser", "password123");
        Assert.True(result); // Case-sensitive usernames.
    }

    [Fact]
    public void Login_ShouldReturnFalse_ForUnregisteredUser()
    {
        var userManager = new UserManager();
        var result = userManager.Login("unregisteredUser", "password123");
        Assert.False(result);
    }

    [Theory]
    [InlineData("user1", "pass1", true)]
    [InlineData("user2", "pass2", true)]
    [InlineData("user1", "pass1", false)] // Duplicate
    public void Register_ShouldHandleMultipleUsers(string username, string password, bool expected)
    {
        var userManager = new UserManager();
        userManager.Register("user1", "pass1");
        var result = userManager.Register(username, password);
        Assert.Equal(expected, result);
    }
}