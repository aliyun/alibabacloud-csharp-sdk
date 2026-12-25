// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class ListConsumersResponseBody : TeaModel {
        /// <summary>
        /// <para>The response code.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Ok</para>
        /// </summary>
        [NameInMap("code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <para>The response data.</para>
        /// </summary>
        [NameInMap("data")]
        [Validation(Required=false)]
        public ListConsumersResponseBodyData Data { get; set; }
        public class ListConsumersResponseBodyData : TeaModel {
            /// <summary>
            /// <para>The count of expiration reminders for all consumers under the same account and gateway type. This count is not affected by the name, description, status filters, or pagination. This field is returned only when includeExpirationSummary is set to true.</para>
            /// </summary>
            [NameInMap("expirationSummary")]
            [Validation(Required=false)]
            public ListConsumersResponseBodyDataExpirationSummary ExpirationSummary { get; set; }
            public class ListConsumersResponseBodyDataExpirationSummary : TeaModel {
                /// <summary>
                /// <para>The number of unexpired consumers with a remaining validity period of no more than seven days, including those that are manually disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1</para>
                /// </summary>
                [NameInMap("aboutToExpire")]
                [Validation(Required=false)]
                public long? AboutToExpire { get; set; }

                /// <summary>
                /// <para>The number of expired consumers, including those that are manually disabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>2</para>
                /// </summary>
                [NameInMap("expired")]
                [Validation(Required=false)]
                public long? Expired { get; set; }

            }

            /// <summary>
            /// <para>The list of consumers.</para>
            /// </summary>
            [NameInMap("items")]
            [Validation(Required=false)]
            public List<ListConsumersResponseBodyDataItems> Items { get; set; }
            public class ListConsumersResponseBodyDataItems : TeaModel {
                /// <summary>
                /// <para>The consumer ID.</para>
                /// 
                /// <b>Example:</b>
                /// <para>cs-csheiftlhtgmp0j0hp4g</para>
                /// </summary>
                [NameInMap("consumerId")]
                [Validation(Required=false)]
                public string ConsumerId { get; set; }

                /// <summary>
                /// <para>The creation timestamp.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1721097861050</para>
                /// </summary>
                [NameInMap("createTimestamp")]
                [Validation(Required=false)]
                public long? CreateTimestamp { get; set; }

                /// <summary>
                /// <para>The publish status of the API in the current environment.</para>
                /// 
                /// <b>Example:</b>
                /// <para>{}</para>
                /// </summary>
                [NameInMap("deployStatus")]
                [Validation(Required=false)]
                public string DeployStatus { get; set; }

                /// <summary>
                /// <para>The description.</para>
                /// 
                /// <b>Example:</b>
                /// <para>Test consumer</para>
                /// </summary>
                [NameInMap("description")]
                [Validation(Required=false)]
                public string Description { get; set; }

                /// <summary>
                /// <para>Specifies whether the consumer is enabled.</para>
                /// 
                /// <b>Example:</b>
                /// <para>true</para>
                /// </summary>
                [NameInMap("enable")]
                [Validation(Required=false)]
                public bool? Enable { get; set; }

                /// <summary>
                /// <para>The expiration time of the consumer. The value is a UNIX timestamp in seconds in UTC. A null value indicates that the consumer is permanently valid.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1893456000</para>
                /// </summary>
                [NameInMap("expireAt")]
                [Validation(Required=false)]
                public long? ExpireAt { get; set; }

                /// <summary>
                /// <para>The expiration status. Valid values: Permanent, InEffect, AboutToExpire, and Expired. The status is accurate to the second. A remaining validity period of exactly seven days is considered AboutToExpire, and an expired period is considered Expired.</para>
                /// 
                /// <b>Example:</b>
                /// <para>InEffect</para>
                /// </summary>
                [NameInMap("expireStatus")]
                [Validation(Required=false)]
                public string ExpireStatus { get; set; }

                /// <summary>
                /// <para>The saved extended information of the consumer.</para>
                /// 
                /// <b>Example:</b>
                /// <para>partner-a</para>
                /// </summary>
                [NameInMap("extInfo")]
                [Validation(Required=false)]
                public string ExtInfo { get; set; }

                /// <summary>
                /// <para>The consumer name.</para>
                /// 
                /// <b>Example:</b>
                /// <para>user-service</para>
                /// </summary>
                [NameInMap("name")]
                [Validation(Required=false)]
                public string Name { get; set; }

                /// <summary>
                /// <para>The update timestamp.</para>
                /// 
                /// <b>Example:</b>
                /// <para>1721123855214</para>
                /// </summary>
                [NameInMap("updateTimestamp")]
                [Validation(Required=false)]
                public long? UpdateTimestamp { get; set; }

            }

            /// <summary>
            /// <para>The page number.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("pageNumber")]
            [Validation(Required=false)]
            public int? PageNumber { get; set; }

            /// <summary>
            /// <para>The number of entries per page.</para>
            /// 
            /// <b>Example:</b>
            /// <para>10</para>
            /// </summary>
            [NameInMap("pageSize")]
            [Validation(Required=false)]
            public int? PageSize { get; set; }

            /// <summary>
            /// <para>The total number of entries.</para>
            /// 
            /// <b>Example:</b>
            /// <para>18</para>
            /// </summary>
            [NameInMap("totalSize")]
            [Validation(Required=false)]
            public int? TotalSize { get; set; }

        }

        /// <summary>
        /// <para>The response message.</para>
        /// 
        /// <b>Example:</b>
        /// <para>success</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Id of the request</para>
        /// 
        /// <b>Example:</b>
        /// <para>9BDD6A7C-CBA7-504F-B8C5-51B9F16590F7</para>
        /// </summary>
        [NameInMap("requestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
