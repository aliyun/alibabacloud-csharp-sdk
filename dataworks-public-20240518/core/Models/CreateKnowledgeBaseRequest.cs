// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateKnowledgeBaseRequest : TeaModel {
        /// <summary>
        /// <para>The idempotency token for the creation request. This parameter is optional. The maximum length is 64 characters, and it cannot be a blank string. Use the same value when the same caller retries the same creation request in the same region. If the same value is used but the request content is different, a conflict is returned. If you omit this parameter, duplicate requests are not guaranteed to create only one knowledge base.</para>
        /// 
        /// <b>Example:</b>
        /// <para>kb-create-sales-001</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The description of the knowledge base. This parameter is optional. The server limits the length to a maximum of 1024 characters.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales metrics and business policy knowledge</para>
        /// </summary>
        [NameInMap("Description")]
        [Validation(Required=false)]
        public string Description { get; set; }

        /// <summary>
        /// <para>The name of the knowledge base. This parameter cannot be empty. The server limits the length to a maximum of 128 characters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Sales knowledge base</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The type of the knowledge base. Valid values: PERSONAL: personal knowledge base. ENTERPRISE: enterprise knowledge base. If you omit this parameter, the default value is PERSONAL. Creating an enterprise knowledge base requires the corresponding enterprise knowledge base capabilities.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PERSONAL</para>
        /// </summary>
        [NameInMap("Type")]
        [Validation(Required=false)]
        public string Type { get; set; }

    }

}
