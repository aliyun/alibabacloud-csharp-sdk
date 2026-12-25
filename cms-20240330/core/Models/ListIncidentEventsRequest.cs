// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListIncidentEventsRequest : TeaModel {
        /// <summary>
        /// <para>The array index used for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("arrayIndex")]
        [Validation(Required=false)]
        public string ArrayIndex { get; set; }

        /// <summary>
        /// <para>The dimension. Valid values: 1 (bill ID), 2 (order number), 3 (approval ticket), and 4 (invoice title).</para>
        /// 
        /// <b>Example:</b>
        /// <para>[&quot;API&quot;,&quot;ParentUid&quot;]</para>
        /// </summary>
        [NameInMap("dimension")]
        [Validation(Required=false)]
        public string Dimension { get; set; }

        /// <summary>
        /// <para>The end time of the query time range, inclusive. Use a UNIX timestamp in milliseconds. The maximum time span between the start time and end time is 30 days.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1782950400000</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The field path.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Region&quot;</para>
        /// </summary>
        [NameInMap("groupBy")]
        [Validation(Required=false)]
        public string GroupBy { get; set; }

        /// <summary>
        /// <para>The UUID of the associated incident used for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>a1b2c3d4-e5f6-7890-abcd-ef1234567890</para>
        /// </summary>
        [NameInMap("incidentUuid")]
        [Validation(Required=false)]
        public string IncidentUuid { get; set; }

        /// <summary>
        /// <para>Filters resources by labels. The available labels are described as follows:</para>
        /// <list type="bullet">
        /// <item><description>metricCategory: the description of the metric category.</description></item>
        /// <item><description>alertEnable: specifies whether to enable alerting.</description></item>
        /// <item><description>alertUnit: the recommended alert unit.</description></item>
        /// <item><description>unitFactor: the unit conversion factor.</description></item>
        /// <item><description>minAlertPeriod: the minimum alert period.</description></item>
        /// <item><description>productCategory: the product category.</description></item>
        /// </list>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;name&quot;:&quot;productCategory&quot;,&quot;value&quot;:&quot;enhanced_nat_gateway&quot;}]</para>
        /// </summary>
        [NameInMap("labels")]
        [Validation(Required=false)]
        public string Labels { get; set; }

        /// <summary>
        /// <para>The maximum number of results to return. The maximum value is 200.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJjdXJzb3IiOjEwfQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The resource domain name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ecs</para>
        /// </summary>
        [NameInMap("resourceDomain")]
        [Validation(Required=false)]
        public string ResourceDomain { get; set; }

        /// <summary>
        /// <para>The resource entity ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-xxxxxxxxxxxx</para>
        /// </summary>
        [NameInMap("resourceEntityId")]
        [Validation(Required=false)]
        public string ResourceEntityId { get; set; }

        /// <summary>
        /// <para>The resource entity type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>instance</para>
        /// </summary>
        [NameInMap("resourceEntityType")]
        [Validation(Required=false)]
        public string ResourceEntityType { get; set; }

        /// <summary>
        /// <para>The resource property conditions.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{}</para>
        /// </summary>
        [NameInMap("resourceProps")]
        [Validation(Required=false)]
        public string ResourceProps { get; set; }

        /// <summary>
        /// <para>The resource tags.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;key&quot;:&quot;env&quot;,&quot;value&quot;:&quot;prod&quot;}]</para>
        /// </summary>
        [NameInMap("resourceTags")]
        [Validation(Required=false)]
        public string ResourceTags { get; set; }

        /// <summary>
        /// <para>The severity level.</para>
        /// 
        /// <b>Example:</b>
        /// <para>P1</para>
        /// </summary>
        [NameInMap("severity")]
        [Validation(Required=false)]
        public string Severity { get; set; }

        /// <summary>
        /// <para>The start time of the query time range, inclusive. Use a UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1782864000000</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>Filters events by status. Valid values: <c>1</c> (alert event), <c>2</c> (one-time event), and <c>100</c> (alert recovery event).</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public int? Status { get; set; }

        /// <summary>
        /// <para>The text index used for filtering.</para>
        /// 
        /// <b>Example:</b>
        /// <para>keyword</para>
        /// </summary>
        [NameInMap("textIndex")]
        [Validation(Required=false)]
        public string TextIndex { get; set; }

        /// <summary>
        /// <para>The session title.</para>
        /// 
        /// <b>Example:</b>
        /// <para>testLive</para>
        /// </summary>
        [NameInMap("title")]
        [Validation(Required=false)]
        public string Title { get; set; }

        /// <summary>
        /// <para>The workspace ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>workspace-test</para>
        /// </summary>
        [NameInMap("workspace")]
        [Validation(Required=false)]
        public string Workspace { get; set; }

    }

}
