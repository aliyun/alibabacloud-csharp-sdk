// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class RemoveQuotaRoutingRuleRequest : TeaModel {
        /// <summary>
        /// <para>The quota path type. Only nickname is supported. If omitted, the default value is nickname.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nickname</para>
        /// </summary>
        [NameInMap("pathType")]
        [Validation(Required=false)]
        public string PathType { get; set; }

        /// <summary>
        /// <para>The name path of the sub-quota, which consists of the parent quota name and the sub-quota name connected by a number sign.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>example_quota#example_subquota</para>
        /// </summary>
        [NameInMap("quotaPath")]
        [Validation(Required=false)]
        public string QuotaPath { get; set; }

    }

}
