using SpotifyAPI.Web;

namespace BenFryMusic.Services;

public class SpotifyService
{
    private readonly SpotifyClient _sp;

    public SpotifyService(string clientId, string clientSecret)
    {
        var config = SpotifyClientConfig.CreateDefault()
            .WithAuthenticator(new ClientCredentialsAuthenticator(clientId, clientSecret));
        _sp = new SpotifyClient(config);
    }

    public async Task<IEnumerable<SimpleAlbum>> SearchAlbum(string searchString)
    {
        var searchRequest = new SearchRequest(
            SearchRequest.Types.Album, searchString);
        var response = await _sp.Search.Item(searchRequest);

        var results = new List<SimpleAlbum>();
        
        await foreach (var item in _sp.Paginate(response.Albums, (s) => s.Albums))
        {
            results.Add(item);

            if (results.Count == 15) break;
        }
        
        return results;
    }

}