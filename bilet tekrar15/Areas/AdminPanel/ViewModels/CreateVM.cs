namespace bilet_tekrar15.Areas.AdminPanel.ViewModels
{
    public class CreateVM
    {
        public string ImageURL {  get; set; }
        public string Name { get; set; }    
        public string Title { get; set; }    
        public IFormFile? imageFile {  get; set; }
    }
}
