namespace Pnukee.ERP.Web.WebControls
{

    public class OkActionButton : ActionButtonWebControl
    {
        public OkActionButton() : base("fa-solid fa-check text-success", "confirm", "Confirmar")
        {
        }
    }
    public class ConfirmActionButton : OkActionButton
    {
    }

    public class CancelActionButton : ActionButtonWebControl
    {
        public CancelActionButton() : base("fa-sharp fa-solid fa-circle-xmark text-danger", "cancel", "Cancelar")
        {
        }
    }
    public class DeleteActionButton : ActionButtonWebControl
    {
        public DeleteActionButton() : base("fa-solid fa-trash-xmark text-danger", "delete", "Excluir")
        {
        }
    }
    public class EditActionButton : ActionButtonWebControl
    {
        public EditActionButton() : base("fa-solid fa-pencil", "edit", "Editar")
        {
        }
    }
    public class AddActionButton : ActionButtonWebControl
    {
        public AddActionButton() : base("fa-solid fa-circle-plus text-success", "add", "Adicionar")
        {
        }
    }
}
