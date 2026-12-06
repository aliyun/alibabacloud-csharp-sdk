// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class GetQuotaRoutingRuleResponseBody : TeaModel {
        /// <summary>
        /// <para>The configuration of the specified routing rule.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public GetQuotaRoutingRuleResponseBodyData Data { get; set; }
        public class GetQuotaRoutingRuleResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The routing mode of the rule. The example indicates the exclusive mode.</para>
            /// 
            /// <b>Example:</b>
            /// <para>EXCLUSIVE</para>
            /// </summary>
            [NameInMap("mode")]
            [Validation(Required=false)]
            public string Mode { get; set; }

            /// <summary>
            /// <para>The name of the routing rule.</para>
            /// 
            /// <b>Example:</b>
            /// <para>example_route_rule</para>
            /// </summary>
            [NameInMap("name")]
            [Validation(Required=false)]
            public string Name { get; set; }

            /// <summary>
            /// <para>The matched job priority range.</para>
            /// </summary>
            [NameInMap("priorityRange")]
            [Validation(Required=false)]
            public List<int?> PriorityRange { get; set; }

            /// <summary>
            /// <para>The list of matched product IDs.</para>
            /// </summary>
            [NameInMap("productIdList")]
            [Validation(Required=false)]
            public List<string> ProductIdList { get; set; }

            /// <summary>
            /// <para>The list of matched project names.</para>
            /// </summary>
            [NameInMap("projectList")]
            [Validation(Required=false)]
            public List<string> ProjectList { get; set; }

            /// <summary>
            /// <para>The additional settings of the rule, returned as key-value pairs.</para>
            /// 
            /// <b>Example:</b>
            /// <para>{&quot;odps.sql.type.system.odps2&quot;:&quot;true&quot;}</para>
            /// </summary>
            [NameInMap("settings")]
            [Validation(Required=false)]
            public Dictionary<string, string> Settings { get; set; }

            /// <summary>
            /// <para>The list of matched job types.</para>
            /// </summary>
            [NameInMap("typeList")]
            [Validation(Required=false)]
            public List<string> TypeList { get; set; }

            /// <summary>
            /// <para>The list of matched user identifiers.</para>
            /// </summary>
            [NameInMap("userList")]
            [Validation(Required=false)]
            public List<string> UserList { get; set; }

        }

        /// <summary>
        /// <para>The ID of the request. You can use the request ID to query request logs and troubleshoot issues.</para>
        /// 
        /// <b>Example:</b>
        /// <para>A9E5C7F4-42AC-4FFA-9019-B6B2B57983EF</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
