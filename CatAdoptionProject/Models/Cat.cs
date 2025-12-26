namespace CatAdoptionProject.Models
{
    public class Cat
    {
        public int Id { get; set; } // رقم تعريفي تلقائي لكل قطة
        public string Name { get; set; } // اسم القطة
        public string Breed { get; set; } // سلالة القطة (مثل شيرازي أو سيامي)
        public int Age { get; set; } // عمر القطة
        public string Description { get; set; } // وصف عن شخصية القطة
        public string ImagePath { get; set; } // مكان حفظ صورة القطة في المشروع
    }
}
