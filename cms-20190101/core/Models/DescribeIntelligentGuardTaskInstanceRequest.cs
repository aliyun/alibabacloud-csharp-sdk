// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DescribeIntelligentGuardTaskInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The identifier of the protection type, which is used to filter instances that have protection records of this type. The returned list of protection statuses may still include other protection types for the instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>NetOutRatePercentageRaise</para>
        /// </summary>
        [NameInMap("GuardType")]
        [Validation(Required=false)]
        public string GuardType { get; set; }

        /// <summary>
        /// <para>The ID of the protected instance, which is used to filter the specific instance.</para>
        /// 
        /// <b>Example:</b>
        /// <para>eip-bp1example00000000000</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        /// <summary>
        /// <para>The page number to return. Pages start from 1. Default value: 1.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1</para>
        /// </summary>
        [NameInMap("PageNumber")]
        [Validation(Required=false)]
        public int? PageNumber { get; set; }

        /// <summary>
        /// <para>The maximum number of instance IDs to return per page. The instance IDs are deduplicated before pagination. Default value: 10.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10</para>
        /// </summary>
        [NameInMap("PageSize")]
        [Validation(Required=false)]
        public int? PageSize { get; set; }

        /// <summary>
        /// <para>The ID (UUID) of the intelligent protection task, which is used to filter the instances protected by the task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>2fdcdb67-1d4c-4182-b5fe-0c13bb870ec4</para>
        /// </summary>
        [NameInMap("TaskId")]
        [Validation(Required=false)]
        public string TaskId { get; set; }

    }

}
