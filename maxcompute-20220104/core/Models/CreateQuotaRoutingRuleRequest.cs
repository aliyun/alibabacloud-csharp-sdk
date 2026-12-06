// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class CreateQuotaRoutingRuleRequest : TeaModel {
        /// <summary>
        /// <para>The JSON configuration of the routing rule. It includes the rule name and routing mode, and allows you to specify matching items or job types.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;name&quot;:&quot;example_route_rule&quot;,&quot;mode&quot;:&quot;EXCLUSIVE&quot;,&quot;projectList&quot;:[&quot;example_project&quot;],&quot;typeList&quot;:[&quot;SQL&quot;]}</para>
        /// </summary>
        [NameInMap("body")]
        [Validation(Required=false)]
        public string Body { get; set; }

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
        /// <para>The name path of the sub-quota, which consists of the parent quota name and the sub-quota name joined by a hash.</para>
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
