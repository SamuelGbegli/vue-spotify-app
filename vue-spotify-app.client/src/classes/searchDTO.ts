export default class SearchDTO{
  query: string = "";
  album: string = "";
  artist: string = "";
  track: string = "";
  year: string = "";
  ISRC: string = "";
  genre: string = "";
  UPC: string = "";
  newAlbums: boolean = false;
  hipsterAlbums: boolean = false;
  itemTypes: string[] = [];

  offset: number = 0;

  getNewPageDTO(type: string, offset: number): SearchDTO {
    const newDTO = new SearchDTO();

    newDTO.query = this.query;
    newDTO.album = this.album;
    newDTO.artist = this.artist;
    newDTO.track = this.track;
    newDTO.year = this.year;
    newDTO.ISRC = this.ISRC;
    newDTO.genre = this.genre;
    newDTO.UPC = this.UPC;
    newDTO.newAlbums = this.newAlbums;
    newDTO.hipsterAlbums = this.hipsterAlbums;

    newDTO.itemTypes = this.itemTypes;
    newDTO.offset = offset;

    console.log(`New offset = ${newDTO.offset}`)

    return newDTO;
  }
}
