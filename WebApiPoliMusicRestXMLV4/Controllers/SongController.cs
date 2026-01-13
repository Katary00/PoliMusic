using System.Collections.Generic;
using System.Net;
using System.Net.Http;
using System.Web.Http;
using WebApiPoliMusicRestXMLV4.Models;
using WebApiPoliMusicRestXMLV4.Repositories;

namespace WebApiPoliMusicRestXMLV4.Controllers
{
    [RoutePrefix("api/songs")]
    public class SongController : ApiController
    {
        private readonly SongRepository _repo = new SongRepository();

        // GET api/songs
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            var list = _repo.GetAll();
            return Ok(list);
        }

        // GET api/songs/5
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var item = _repo.GetById(id);
            if (item == null)
                return NotFound();
            return Ok(item);
        }

        // POST api/songs
        [HttpPost]
        [Route("")]
        public IHttpActionResult Post([FromBody] SongModel song)
        {
            if (song == null)
                return BadRequest("song is null");

            var r = _repo.Create(song);
            if (r > 0)
                return Created("/api/songs", song);
            return InternalServerError();
        }

        // PUT api/songs/5
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Put(int id, [FromBody] SongModel song)
        {
            if (song == null)
                return BadRequest("song is null");

            song.Id = id;
            var r = _repo.Update(song);
            if (r > 0)
                return StatusCode(HttpStatusCode.NoContent);
            return NotFound();
        }

        // DELETE api/songs/5
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            var r = _repo.Delete(id);
            if (r > 0)
                return StatusCode(HttpStatusCode.NoContent);
            return NotFound();
        }
    }
}