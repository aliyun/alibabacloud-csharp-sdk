// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class ManageAgentEntitlementsRequest : TeaModel {
        /// <summary>
        /// <para>The entitlement operation. Valid values: <c>QUERY</c> (query), <c>UPGRADE</c> (upgrade), and <c>DOWNGRADE</c> (downgrade).</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>QUERY</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The target edition. Required for upgrades and downgrades.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROFESSIONAL</para>
        /// </summary>
        [NameInMap("edition")]
        [Validation(Required=false)]
        public string Edition { get; set; }

        /// <summary>
        /// <para>The idempotency key. Required for upgrades and downgrades. Retries for the same operation must reuse the original value. The value must be 1 to 64 characters in length and can contain letters, digits, periods (.), underscores (_), and hyphens (-).</para>
        /// 
        /// <b>Example:</b>
        /// <para>entitlement-change-001</para>
        /// </summary>
        [NameInMap("operationId")]
        [Validation(Required=false)]
        public string OperationId { get; set; }

    }

}
