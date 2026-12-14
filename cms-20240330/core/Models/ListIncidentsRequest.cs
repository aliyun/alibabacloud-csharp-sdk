// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListIncidentsRequest : TeaModel {
        /// <summary>
        /// <para>The array node index.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
        /// </summary>
        [NameInMap("arrayIndex")]
        [Validation(Required=false)]
        public string ArrayIndex { get; set; }

        /// <summary>
        /// <para>The effective end time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1762949372000</para>
        /// </summary>
        [NameInMap("endTime")]
        [Validation(Required=false)]
        public long? EndTime { get; set; }

        /// <summary>
        /// <para>The maximum number of results to return for the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token.</para>
        /// 
        /// <b>Example:</b>
        /// <para>aW5jaWRlbnQtbmV4dC1wYWdlLTI=</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>The comparison operator that determines how to match tag values.</para>
        /// 
        /// <b>Example:</b>
        /// <para>lessThan</para>
        /// </summary>
        [NameInMap("operator")]
        [Validation(Required=false)]
        public string Operator { get; set; }

        /// <summary>
        /// <para>The memory owner.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test</para>
        /// </summary>
        [NameInMap("owner")]
        [Validation(Required=false)]
        public string Owner { get; set; }

        /// <summary>
        /// <para>The account ID of the participant.</para>
        /// 
        /// <b>Example:</b>
        /// <para>user-contact-001</para>
        /// </summary>
        [NameInMap("participant")]
        [Validation(Required=false)]
        public string Participant { get; set; }

        /// <summary>
        /// <para>The backup plan ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1300000107</para>
        /// </summary>
        [NameInMap("planId")]
        [Validation(Required=false)]
        public string PlanId { get; set; }

        /// <summary>
        /// <para>The UUID of the associated incident.</para>
        /// 
        /// <b>Example:</b>
        /// <para>The UUID of the target incident to disassociate.</para>
        /// </summary>
        [NameInMap("relatedIncidentUuid")]
        [Validation(Required=false)]
        public string RelatedIncidentUuid { get; set; }

        /// <summary>
        /// <para>The resource product, such as ECS.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ECS</para>
        /// </summary>
        [NameInMap("resourceDomain")]
        [Validation(Required=false)]
        public string ResourceDomain { get; set; }

        /// <summary>
        /// <para>The resource entity ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp1234567890abcdef</para>
        /// </summary>
        [NameInMap("resourceEntityId")]
        [Validation(Required=false)]
        public string ResourceEntityId { get; set; }

        /// <summary>
        /// <para>The resource entity type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ACS::ECS::Instance</para>
        /// </summary>
        [NameInMap("resourceEntityType")]
        [Validation(Required=false)]
        public string ResourceEntityType { get; set; }

        /// <summary>
        /// <para>The list of resource properties.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;resourceDomain&quot;:&quot;ECS&quot;}]</para>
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
        /// <para>The root cause category.</para>
        /// 
        /// <b>Example:</b>
        /// <para>CONFIGURATION_ERROR</para>
        /// </summary>
        [NameInMap("rootCauseCategory")]
        [Validation(Required=false)]
        public string RootCauseCategory { get; set; }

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
        /// <para>The solution description.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Normal operation is restored after restarting the service</para>
        /// </summary>
        [NameInMap("solution")]
        [Validation(Required=false)]
        public string Solution { get; set; }

        /// <summary>
        /// <para>The effective start time.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1764296003000</para>
        /// </summary>
        [NameInMap("startTime")]
        [Validation(Required=false)]
        public long? StartTime { get; set; }

        /// <summary>
        /// <para>The collector state.</para>
        /// 
        /// <b>Example:</b>
        /// <para>triggered</para>
        /// </summary>
        [NameInMap("state")]
        [Validation(Required=false)]
        public string State { get; set; }

        /// <summary>
        /// <para>The tag array.</para>
        /// 
        /// <b>Example:</b>
        /// <para>[{&quot;key&quot;:&quot;biz_line&quot;,&quot;value&quot;:&quot;02 Cloud Payment Gateway&quot;}]</para>
        /// </summary>
        [NameInMap("tags")]
        [Validation(Required=false)]
        public string Tags { get; set; }

        /// <summary>
        /// <para>The text node index.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0</para>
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
        /// <para>The workspace name.</para>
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
