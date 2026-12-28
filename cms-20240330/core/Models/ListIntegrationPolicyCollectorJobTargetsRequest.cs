// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListIntegrationPolicyCollectorJobTargetsRequest : TeaModel {
        /// <summary>
        /// <para>The bound resource ID. This parameter is used when the policy ID is unavailable in container scenarios.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ca1234b1234567abc1def2a34b56789ab</para>
        /// </summary>
        [NameInMap("bindResourceId")]
        [Validation(Required=false)]
        public string BindResourceId { get; set; }

        /// <summary>
        /// <para>The name of the collector used in scenarios without a release. You can obtain the collectorName from the response of ListIntegrationPolicyCollectors and pass it together with integrationPolicyId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>sample-probe</para>
        /// </summary>
        [NameInMap("collectorName")]
        [Validation(Required=false)]
        public string CollectorName { get; set; }

        /// <summary>
        /// <para>The release name of the collector.</para>
        /// 
        /// <b>Example:</b>
        /// <para>collector:sample-probe:sample:policy-1a2345678b9c01234d5678901ef2a345</para>
        /// </summary>
        [NameInMap("collectorReleaseName")]
        [Validation(Required=false)]
        public string CollectorReleaseName { get; set; }

        /// <summary>
        /// <para>The policy ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>policy-1a2345678b9c01234d5678901ef2a345</para>
        /// </summary>
        [NameInMap("integrationPolicyId")]
        [Validation(Required=false)]
        public string IntegrationPolicyId { get; set; }

        /// <summary>
        /// <para>The job name. If this parameter is specified, the target list is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prometheus</para>
        /// </summary>
        [NameInMap("jobName")]
        [Validation(Required=false)]
        public string JobName { get; set; }

        /// <summary>
        /// <para>The keyword used to filter collection tasks by performing a contains match on the task name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>prom</para>
        /// </summary>
        [NameInMap("jobNameFilter")]
        [Validation(Required=false)]
        public string JobNameFilter { get; set; }

        /// <summary>
        /// <para>The service discovery or target labels. This parameter takes effect only when the target list is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;job&quot;:&quot;prometheus&quot;}</para>
        /// </summary>
        [NameInMap("labels")]
        [Validation(Required=false)]
        public Dictionary<string, string> Labels { get; set; }

        /// <summary>
        /// <para>The maximum number of entries to return on a single page.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public string MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pagecursor0000000000000000000000000000000000000000000000000000000000000000000002</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The target state, such as up, down, or unknown. This parameter takes effect only when the target list is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>down</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The target IP address. This parameter takes effect only when the target list is queried.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127.0.0.1</para>
        /// </summary>
        [NameInMap("targetIp")]
        [Validation(Required=false)]
        public string TargetIp { get; set; }

    }

}
