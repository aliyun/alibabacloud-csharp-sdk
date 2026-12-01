// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261127.Models
{
    public class ManageAgentEntitlementsRequest : TeaModel {
        /// <summary>
        /// <para>The entitlement operation. Valid values: <c>QUERY</c> for querying, <c>UPGRADE</c> for upgrading, and <c>DOWNGRADE</c> for downgrading.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>QUERY</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>The target edition. This parameter is required for upgrades and downgrades.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROFESSIONAL</para>
        /// </summary>
        [NameInMap("edition")]
        [Validation(Required=false)]
        public string Edition { get; set; }

        /// <summary>
        /// <para>The idempotency token. This parameter is required for upgrades and downgrades. Use the same value for retries of the same operation. The value must be 1 to 64 characters in length and can contain letters, digits, and the following special characters: <c>.</c>, <c>_</c>, and <c>-</c>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>entitlement-change-001</para>
        /// </summary>
        [NameInMap("operationId")]
        [Validation(Required=false)]
        public string OperationId { get; set; }

    }

}
