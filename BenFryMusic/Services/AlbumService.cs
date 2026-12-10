using Microsoft.EntityFrameworkCore;
using BenFryMusic.Entities;
using BenFryMusic.Context;

namespace BenFryMusic.Services;

public class AlbumService
{
    private IDbContextFactory<MyDbContext> _dbContextFactory;

    public AlbumService(IDbContextFactory<MyDbContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public int AddAlbum(Album album)
    {
        using (var context = _dbContextFactory.CreateDbContext())
        {
            context.Albums.Add(album);
            context.SaveChanges();
            return album.Id;
        }
    }

    public List<Album> GetAllAlbums()
    {
        using (var context = _dbContextFactory.CreateDbContext())
        {
            var albums = context.Albums.ToList();
            return albums;
        }
    }
    
    public List<AlbumNote> GetUnReviewedAlbumNotes()
    {
        using (var context = _dbContextFactory.CreateDbContext())
        {
            var albumNotes = context.AlbumNotes
                .Where(a => a.Album.DateListened == null)
                .Include(n => n.Album).ToList();
            return albumNotes;
        }
    }
    
    public int AddAlbumNote(AlbumNote note)
    {
        using (var context = _dbContextFactory.CreateDbContext())
        {
            context.AlbumNotes.Add(note);
            context.SaveChanges();
            return note.Id;
        }
    }
    
    public void UpdateAlbum(Album album)
    {
        using (var context = _dbContextFactory.CreateDbContext())
        {
            context.Albums.Update(album);
            context.SaveChanges();
        }
    }
}