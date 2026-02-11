using Microsoft.AspNetCore.Razor.TagHelpers;

namespace Pnukee.ERP.Web.TagHelpers
{
    [HtmlTargetElement("okactionbutton", ParentTag = "actionbuttons", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class OkActionButtonTagHelper : ActionButtonTagHelper
    {
        public OkActionButtonTagHelper()
        {
            this.IconClass = "fa-solid fa-check text-success";
            this.Title = "Confirmar";
            this.Action = "confirm";
        }
    }

    [HtmlTargetElement("cancelactionbutton", ParentTag = "actionbuttons", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class CancelActionButtonTagHelper : ActionButtonTagHelper
    {
        public CancelActionButtonTagHelper()
        {
            this.IconClass = "fa-sharp fa-solid fa-circle-xmark text-danger";
            this.Title = "Cancelar";
            this.Action = "cancel";
        }
    }

    [HtmlTargetElement("deleteactionbutton", ParentTag = "actionbuttons", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class DeleteActionButtonTagHelper : ActionButtonTagHelper
    {
        public DeleteActionButtonTagHelper()
        {
            this.IconClass = "fa-solid fa-trash-xmark text-danger";
            this.Title = "Excluir";
            this.Action = "delete";
        }
    }

    [HtmlTargetElement("editactionbutton", ParentTag = "actionbuttons", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class EditActionButtonTagHelper : ActionButtonTagHelper
    {
        public EditActionButtonTagHelper()
        {
            this.IconClass = "fa-solid fa-pencil";
            this.Title = "Editar";
            this.Action = "edit";
        }
    }

    [HtmlTargetElement("addactionbutton", ParentTag = "actionbuttons", TagStructure = TagStructure.NormalOrSelfClosing)]
    public class AddActionButtonTagHelper : ActionButtonTagHelper
    {
        public AddActionButtonTagHelper()
        {

            this.IconClass = "fa-solid fa-circle-plus text-success";
            this.Title = "Adicionar";
            this.Action = "add";
        }
    }

}
