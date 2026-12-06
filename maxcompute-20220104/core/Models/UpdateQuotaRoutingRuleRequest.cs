// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class UpdateQuotaRoutingRuleRequest : TeaModel {
        /// <summary>
        /// <para>The updated JSON configuration for the routing rule. You can specify a new rule name, routing mode, and matching conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;name&quot;:&quot;example_route_rule&quot;,&quot;mode&quot;:&quot;EXCLUSIVE&quot;,&quot;projectList&quot;:[&quot;example_project&quot;],&quot;typeList&quot;:[&quot;SQL&quot;]}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

        /// <summary>
        /// <para>The quota path type. Only nickname is supported. If this parameter is omitted, nickname is used by default.</para>
        /// 
        /// <b>Example:</b>
        /// <para>nickname</para>
        /// </summary>
        [NameInMap("pathType")]
        [Validation(Required=false)]
        public string PathType { get; set; }

        /// <summary>
        /// <para>The name path of the sub-quota, which consists of the parent quota name and the sub-quota name separated by a number sign.</para>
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
