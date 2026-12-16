// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.WebsiteBuild20250429.Models
{
    public class CreateDesignLoginTicketForPartnerResponseBody : TeaModel {
        /// <summary>
        /// <para>The short-term password-free login information for the designer returned when the link is successfully issued.</para>
        /// </summary>
        [NameInMap("Module")]
        [Validation(Required=false)]
        public CreateDesignLoginTicketForPartnerResponseBodyModule Module { get; set; }
        public class CreateDesignLoginTicketForPartnerResponseBodyModule : TeaModel {
            /// <summary>
            /// <para>The complete HTTPS password-free login URL of the designer workbench, which includes a short-term ticket. This URL is used for direct browser redirection. Do not record the original URL in logs.</para>
            /// 
            /// <b>Example:</b>
            /// <para><a href="https://workbench.example.com/wxz/launch?website_ticket=demo-only-design-ticket&siteId=WS20261218000000000001">https://workbench.example.com/wxz/launch?website_ticket=demo-only-design-ticket&amp;siteId=WS20261218000000000001</a></para>
            /// </summary>
            [NameInMap("LoginUrl")]
            [Validation(Required=false)]
            public string LoginUrl { get; set; }

        }

        /// <summary>
        /// <para>The unique identifier of the current OpenAPI request. This ID is used for log troubleshooting and joint debugging.</para>
        /// 
        /// <b>Example:</b>
        /// <para>4F795B1E-6214-4B2F-8D98-308C1CD0A6DA</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
