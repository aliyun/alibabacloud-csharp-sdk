// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.AgentCore20260804.Models
{
    public class UpdateKnowledgeBaseShrinkRequest : TeaModel {
        /// <summary>
        /// <para>Provide at least one field to update. Unprovided fields remain unchanged. To clear the description, pass an empty string for the description field. If the description field is omitted, it is not modified.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string BodyShrink { get; set; }

        /// <summary>
        /// <para>Optional. For the same knowledge base, a retry with the same clientToken and identical update content returns the accepted result without making further modifications. If the content differs, an IdempotencyConflict error is returned.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kb-update-001</para>
        /// </summary>
        [NameInMap("clientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

    }

}
