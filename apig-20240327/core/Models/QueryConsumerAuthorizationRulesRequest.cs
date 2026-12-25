// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.APIG20240327.Models
{
    public class QueryConsumerAuthorizationRulesRequest : TeaModel {
        /// <summary>
        /// <para>The API name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>api-xx</para>
        /// </summary>
        [NameInMap("apiNameLike")]
        [Validation(Required=false)]
        public string ApiNameLike { get; set; }

        /// <summary>
        /// <para>The consumer group ID. If specified, the authorization rules of this consumer group are queried. You must specify at least one of the following parameters as a query condition: resourceId, parentResourceId, consumerId, and consumerGroupId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>csg-8c13d2b4f8a1</para>
        /// </summary>
        [NameInMap("consumerGroupId")]
        [Validation(Required=false)]
        public string ConsumerGroupId { get; set; }

        /// <summary>
        /// <para>The consumer group name for fuzzy match.</para>
        /// 
        /// <b>Example:</b>
        /// <para>team</para>
        /// </summary>
        [NameInMap("consumerGroupNameLike")]
        [Validation(Required=false)]
        public string ConsumerGroupNameLike { get; set; }

        /// <summary>
        /// <para>The consumer ID. You must specify at least one of the following parameters as a query condition: resourceId, parentResourceId, consumerId, and consumerGroupId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cs-ct21c16m1hkp64hk6qmg</para>
        /// </summary>
        [NameInMap("consumerId")]
        [Validation(Required=false)]
        public string ConsumerId { get; set; }

        /// <summary>
        /// <para>The consumer name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>consumer-xxx</para>
        /// </summary>
        [NameInMap("consumerNameLike")]
        [Validation(Required=false)]
        public string ConsumerNameLike { get; set; }

        /// <term><b>Obsolete</b></term>
        /// 
        /// <summary>
        /// <para>The environment ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>env-cpqnr6tlhtgubc***</para>
        /// </summary>
        [NameInMap("environmentId")]
        [Validation(Required=false)]
        [Obsolete]
        public string EnvironmentId { get; set; }

        /// <summary>
        /// <para>The gateway ID. When provided, the server validates ownership and filters by the unique active default environment of this gateway. When provided together with environmentId, both must belong to the same gateway.</para>
        /// 
        /// <b>Example:</b>
        /// <para>gw-xxxxxxxx</para>
        /// </summary>
        [NameInMap("gatewayId")]
        [Validation(Required=false)]
        public string GatewayId { get; set; }

        /// <summary>
        /// <para>Specifies whether to group by API.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("groupByApi")]
        [Validation(Required=false)]
        public bool? GroupByApi { get; set; }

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
        /// <para>The page size.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("pageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The parent resource ID. You must specify at least one of the following parameters as a query condition: resourceId, parentResourceId, consumerId, and consumerGroupId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ha-cn-li942gy8p01</para>
        /// </summary>
        [NameInMap("parentResourceId")]
        [Validation(Required=false)]
        public string ParentResourceId { get; set; }

        /// <summary>
        /// <para>The principal type. Valid values: Consumer and ConsumerGroup.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ConsumerGroup</para>
        /// </summary>
        [NameInMap("principalType")]
        [Validation(Required=false)]
        public string PrincipalType { get; set; }

        /// <summary>
        /// <para>The resource ID. You must specify at least one of the following parameters as a query condition: resourceId, parentResourceId, consumerId, and consumerGroupId.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ha-cn-li942gy8p03</para>
        /// </summary>
        [NameInMap("resourceId")]
        [Validation(Required=false)]
        public string ResourceId { get; set; }

        /// <summary>
        /// <para>The resource type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>HttpApiRoute</para>
        /// </summary>
        [NameInMap("resourceType")]
        [Validation(Required=false)]
        public string ResourceType { get; set; }

        /// <summary>
        /// <para>The service source type.</para>
        /// 
        /// <b>Example:</b>
        /// <para>K8S</para>
        /// </summary>
        [NameInMap("resourceTypes")]
        [Validation(Required=false)]
        public string ResourceTypes { get; set; }

    }

}
