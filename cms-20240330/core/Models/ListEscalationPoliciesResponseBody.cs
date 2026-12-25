// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListEscalationPoliciesResponseBody : TeaModel {
        /// <summary>
        /// <para>The list of alert escalation policies returned on the current page.</para>
        /// </summary>
        [NameInMap("escalationPolicyList")]
        [Validation(Required=false)]
        public List<IncidentEscalationPolicyForView> EscalationPolicyList { get; set; }

        /// <summary>
        /// <para>The maximum number of entries returned in the current request.</para>
        /// 
        /// <b>Example:</b>
        /// <para>20</para>
        /// </summary>
        [NameInMap("maxResults")]
        [Validation(Required=false)]
        public int? MaxResults { get; set; }

        /// <summary>
        /// <para>The pagination token used to retrieve the next page. To retrieve the next page, pass this value to the nextToken request parameter. Pagination ends when the token is empty. Even if the number of entries on the current page reaches the value of maxResults, the next page may still be empty.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ZXhhbXBsZS1jdXJzb3ItMQ==</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>cms_7c4b26d4eb314f7b829ae2fe78965103</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
