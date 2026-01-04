using Firebase.Auth.Providers;
using Firebase.Auth;
using Firebase.Database;
using Firebase.Database.Query;
using GokceMauiOdev.Models;
using Newtonsoft.Json;

namespace GokceMauiOdev.Services;

public class FirebaseServisi
{
    string webApiKey = "AIzaSyDjyRrLWY78SZkkKrvkz87hS1n3Yc3pW7k"; 
    string databaseUrl = "https://gokcemaui-default-rtdb.europe-west1.firebasedatabase.app/";

    FirebaseAuthClient authClient;
    FirebaseClient dbClient;

    public FirebaseServisi()
    {
        var config = new FirebaseAuthConfig { ApiKey = webApiKey, AuthDomain = "gokcemaui.firebaseapp.com", Providers = new FirebaseAuthProvider[] { new EmailProvider() } };
        authClient = new FirebaseAuthClient(config);
        dbClient = new FirebaseClient(databaseUrl);
    }

    public async Task<string> LoginAsync(string email, string password)
    {
        try {
            var userCredential = await authClient.SignInWithEmailAndPasswordAsync(email, password);
            return userCredential.User.Uid;
        } catch { return null; }
    }

    public async Task<string> RegisterAsync(string email, string password)
    {
        try {
            var userCredential = await authClient.CreateUserWithEmailAndPasswordAsync(email, password);
            return userCredential.User.Uid;
        } catch { return null; }
    }

    public async Task GorevEkle(YapilacakGorev item)
    {
        await dbClient.Child("Gorevler").PostAsync(item);
    }

    public async Task<List<YapilacakGorev>> GorevleriGetir()
    {
        var items = await dbClient.Child("Gorevler").OnceAsync<YapilacakGorev>();
        return items.Select(x => {
            var todo = x.Object;
            todo.Key = x.Key;
            return todo;
        }).ToList();
    }

    public async Task GorevSil(string key)
    {
        await dbClient.Child("Gorevler").Child(key).DeleteAsync();
    }
    // Mevcut kodların altına, parantez kapanmadan önce ekle:
    public async Task GorevGuncelle(YapilacakGorev item)
    {
        // Eski verinin üzerine yenisini yazar
        await dbClient.Child("Gorevler").Child(item.Key).PutAsync(item);
    }
}