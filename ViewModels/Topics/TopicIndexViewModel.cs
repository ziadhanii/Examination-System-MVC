namespace ExaminationSystem.ViewModels.Topics;

public class TopicIndexViewModel
{
    public IEnumerable<TopicViewModel> Topics { get; set; } = [];
    public TopicFormViewModel FormModel { get; set; } = new();
    public bool IsEditing => FormModel.Id > 0;
}