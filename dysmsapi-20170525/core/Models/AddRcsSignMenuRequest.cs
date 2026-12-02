// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dysmsapi20170525.Models
{
    public class AddRcsSignMenuRequest : TeaModel {
        /// <summary>
        /// <para>The menu content in JSON format. For more information about the menu format, see the MenuContent fixed menu syntax description below.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;menu&quot;:{&quot;entries&quot;:[{&quot;reply&quot;:{&quot;displayText&quot;:&quot;reply1&quot;,&quot;postback&quot;:{&quot;data&quot;:&quot;set_by_chatbot_reply1&quot;}}}]}}</para>
        /// </summary>
        [NameInMap("MenuContent")]
        [Validation(Required=false)]
        public string MenuContent { get; set; }

        /// <summary>
        /// <para>The name of the text message signature.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Alibaba Cloud</para>
        /// </summary>
        [NameInMap("SignName")]
        [Validation(Required=false)]
        public string SignName { get; set; }

    }

}
