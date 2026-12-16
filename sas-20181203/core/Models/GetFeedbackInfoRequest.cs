// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class GetFeedbackInfoRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the feedback ticket.</para>
        /// <remarks>
        /// <para>You can call the <a href="~~ListFeedback~~">ListFeedback</a> operation to obtain this parameter.</para>
        /// </remarks>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>818a1fa5-42d8-48d8-8a24-8d67ed9e****</para>
        /// </summary>
        [NameInMap("FeedbackId")]
        [Validation(Required=false)]
        public string FeedbackId { get; set; }

        /// <summary>
        /// <para>The language of the request and response messages. Default value: <b>zh</b>. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><b>zh</b>: Chinese.</description></item>
        /// <item><description><b>en</b>: English.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

    }

}
