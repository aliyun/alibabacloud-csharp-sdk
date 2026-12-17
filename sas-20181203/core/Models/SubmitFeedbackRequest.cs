// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class SubmitFeedbackRequest : TeaModel {
        /// <summary>
        /// <para>The list of keys for the uploaded attachments.</para>
        /// </summary>
        [NameInMap("UserAttachments")]
        [Validation(Required=false)]
        public List<string> UserAttachments { get; set; }

        /// <summary>
        /// <para>The feedback content.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The &quot;field&quot; field needs to be made accessible.</para>
        /// </summary>
        [NameInMap("UserContent")]
        [Validation(Required=false)]
        public string UserContent { get; set; }

    }

}
