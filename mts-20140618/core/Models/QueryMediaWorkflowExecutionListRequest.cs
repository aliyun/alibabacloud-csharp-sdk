// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class QueryMediaWorkflowExecutionListRequest : TeaModel {
        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The list of media workflow execution instance IDs. You can obtain the IDs by choosing <b>MPS console</b> &gt; <b>Workflow management</b> &gt; <b>Execution instances</b>. Separate multiple IDs with commas (,). You can query up to 10 IDs at a time.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>48e33690ac19445488c706924321****</para>
        /// </summary>
        [NameInMap("RunIds")]
        [Validation(Required=false)]
        public string RunIds { get; set; }

    }

}
