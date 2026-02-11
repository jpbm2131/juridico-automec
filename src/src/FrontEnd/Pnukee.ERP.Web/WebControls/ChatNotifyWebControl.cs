using Pnukee.Framework.Net;

namespace Pnukee.ERP.Web.WebControls
{
#if !DEBUG
    /*
     *                 <div class="dropdown-menu wmin-lg-400 p-0 chat-win-noty" data-bs-popper="static">
                    <div class="d-flex align-items-center p-3">
                        <h6 class="mb-0">Mensagens</h6>
                        <div class="ms-auto">
                            <a href="#" class="text-body">
                                <i class="ph-plus-circle"></i>
                            </a>
                            <a href="#search_messages" class="text-body ms-2 collapsed" data-bs-toggle="collapse" aria-expanded="false">
                                <i class="ph-magnifying-glass"></i>
                            </a>
                        </div>
                    </div>

                    <div class="collapse" id="search_messages" style="">
                        <div class="px-3 mb-2">
                            <div class="form-control-feedback form-control-feedback-start">
                                <input type="text" class="form-control" placeholder="Search messages">
                                <div class="form-control-feedback-icon">
                                    <i class="ph-magnifying-glass"></i>
                                </div>
                            </div>
                        </div>
                    </div>

                    <div class="dropdown-menu-scrollable pb-2">
                        <a href="#" class="dropdown-item align-items-start text-wrap py-2">
                            <div class="status-indicator-container me-3">
                                <img src="/avatar.jpg?u=2&d=JA990000FFFFFF" class="w-40px h-40px rounded-pill" alt="">
                                <span class="status-indicator bg-warning"></span>
                            </div>

                            <div class="flex-1">
                                <span class="fw-semibold">James Alexander</span>
                                <span class="text-muted float-end fs-sm">04:58</span>
                                <div class="text-muted">who knows, maybe that would be the best thing for me...</div>
                            </div>
                        </a>

                        <a href="#" class="dropdown-item align-items-start text-wrap py-2">
                            <div class="status-indicator-container me-3">
                                <img src="/avatar.jpg?u=3&d=MB990000FFFFFF" class="w-40px h-40px rounded-pill" alt="">
                                <span class="status-indicator bg-success"></span>
                            </div>

                            <div class="flex-1">
                                <span class="fw-semibold">Margo Baker</span>
                                <span class="text-muted float-end fs-sm">12:16</span>
                                <div class="text-muted">That was something he was unable to do because...</div>
                            </div>
                        </a>

                        <a href="#" class="dropdown-item align-items-start text-wrap py-2">
                            <div class="status-indicator-container me-3">
                                <img src="/avatar.jpg?u=4&d=JV0000FFFFFFFF" class="w-40px h-40px rounded-pill" alt="">
                                <span class="status-indicator bg-success"></span>
                            </div>
                            <div class="flex-1">
                                <span class="fw-semibold">Jeremy Victorino</span>
                                <span class="text-muted float-end fs-sm">22:48</span>
                                <div class="text-muted">But that would be extremely strained and suspicious...</div>
                            </div>
                        </a>

                        <a href="#" class="dropdown-item align-items-start text-wrap py-2">
                            <div class="status-indicator-container me-3">
                                <img src="/avatar.jpg?u=5&d=BD00CC00FFFFFF" class="w-40px h-40px rounded-pill" alt="">
                                <span class="status-indicator bg-grey"></span>
                            </div>
                            <div class="flex-1">
                                <span class="fw-semibold">Beatrix Diaz</span>
                                <span class="text-muted float-end fs-sm">Tue</span>
                                <div class="text-muted">What a strenuous career it is that I've chosen...</div>
                            </div>
                        </a>

                        <a href="#" class="dropdown-item align-items-start text-wrap py-2">
                            <div class="status-indicator-container me-3">
                                <img src="/avatar.jpg?u=6&d=RVFF0000FFFFFF" class="w-40px h-40px rounded-pill" alt="">
                                <span class="status-indicator bg-danger"></span>
                            </div>
                            <div class="flex-1">
                                <span class="fw-semibold">Richard Vango</span>
                                <span class="text-muted float-end fs-sm">Mon</span>
                                <div class="text-muted">Other travelling salesmen live a life of luxury...</div>
                            </div>
                        </a>
                    </div>

                    <div class="d-flex border-top py-2 px-3">
                        <a href="#" class="text-body">
                            <i class="ph-checks me-1"></i>
                            Descartar Todos
                        </a>
                        <a href="/globais/chat/" class="text-body ms-auto">
                            Visualizar Todas
                            <i class="ph-arrow-circle-right ms-1"></i>
                        </a>
                    </div>
                </div>
     */
#endif

    public class ChatNotifyWebControl : WebControl
    {
        public ChatNotifyWebControl() : base("li")
        {
            AddClass("nav-item");
            this.ID = "ChatMonitorIcon";
        }
        protected override void ContruirComponente()
        {
            CriarLink();
            CriarJanelaNotificacao();
        }

        private void CriarJanelaNotificacao()
        {

            if (this.Chats.SafeCount() > 0) return;
            CriarWinHeader();
            CriarWinBody();
            CriarWinFooter();
        }

        private void CriarWinFooter()
        {

        }

        private void CriarWinBody()
        {

        }

        private void CriarWinHeader()
        {

        }

        private void CriarLink()
        {

            var A = this.Append("a", "navbar-nav-link navbar-nav-link-icon rounded js-chat-mon-icon",
                new[] {
                new TagAttribute("href", "#"),
                new TagAttribute("data-bs-toggle", "dropdown"),
                new TagAttribute("data-bs-auto-close", "outside"),
                new TagAttribute("aria-expanded", "false"),
            });

            A.Append("i", "ph-chats");

            if (this.Chats.SafeCount() > 0)
            {
                A.Append("span", "badge bg-danger position-absolute top-0 end-0 translate-middle-top zindex-1 rounded-pill mt-1 me-1 js-chatmonitor-badge").InserirTexto(this.Chats.Length.ToString());
            }

        }

        public object[] Chats { get; set; }
    }
}
