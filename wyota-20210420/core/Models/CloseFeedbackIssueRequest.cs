// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Wyota20210420.Models
{
    public class CloseFeedbackIssueRequest : TeaModel {
        /// <summary>
        /// <para>The reason for closing the feedback issue.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The issue has been resolved</para>
        /// </summary>
        [NameInMap("CloseReason")]
        [Validation(Required=false)]
        public string CloseReason { get; set; }

        /// <summary>
        /// <para>The ID of the feedback issue to be closed.</para>
        /// 
        /// <b>Example:</b>
        /// <para>12345</para>
        /// </summary>
        [NameInMap("IssueId")]
        [Validation(Required=false)]
        public long? IssueId { get; set; }

    }

}
