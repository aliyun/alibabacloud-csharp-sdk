// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20240330.Models
{
    public class ListSubscriptionAndNotifyStrategiesResponseBody : TeaModel {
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
        /// <para>The pagination token used to query the next page. To query the next page, pass this value as the <c>nextToken</c> parameter in the next request. If an empty string is returned, no more pages are available.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eyJwIjoyLCJzIjoyMH0</para>
        /// </summary>
        [NameInMap("nextToken")]
        [Validation(Required=false)]
        public string NextToken { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>3e1b8cb2-32eb-4b56-99dd-36b891cf4ec4</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The list of subscription and notification policies returned on the current page.</para>
        /// </summary>
        [NameInMap("subscriptionAndNotifyStrategyList")]
        [Validation(Required=false)]
        public List<SubscriptionAndNotifyStrategyForListView> SubscriptionAndNotifyStrategyList { get; set; }

        /// <summary>
        /// <para>The total number of entries. The actual total number is returned on the first page, and -1 is returned on subsequent pages.</para>
        /// 
        /// <b>Example:</b>
        /// <para>58</para>
        /// </summary>
        [NameInMap("totalCount")]
        [Validation(Required=false)]
        public long? TotalCount { get; set; }

    }

}
