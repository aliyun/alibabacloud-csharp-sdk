// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.QwenB2BChat20261219.Models
{
    public class ManageAgentEntitlementsRequest : TeaModel {
        /// <summary>
        /// <para>权益操作。QUERY 查询，UPGRADE 升级，DOWNGRADE 降级。</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>QUERY</para>
        /// </summary>
        [NameInMap("action")]
        [Validation(Required=false)]
        public string Action { get; set; }

        /// <summary>
        /// <para>目标版本。升级和降级时必填。</para>
        /// 
        /// <b>Example:</b>
        /// <para>PROFESSIONAL</para>
        /// </summary>
        [NameInMap("edition")]
        [Validation(Required=false)]
        public string Edition { get; set; }

        /// <summary>
        /// <para>幂等标识。升降级时必填。同一操作重试沿用原值，格式为 1 至 64 位字母、数字或 ._-。</para>
        /// 
        /// <b>Example:</b>
        /// <para>entitlement-change-001</para>
        /// </summary>
        [NameInMap("operationId")]
        [Validation(Required=false)]
        public string OperationId { get; set; }

    }

}
