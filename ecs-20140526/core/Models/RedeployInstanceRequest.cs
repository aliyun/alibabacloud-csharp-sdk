// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class RedeployInstanceRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to forcibly stop the instance that is in the Running state.</para>
        /// <para>Default value: false.</para>
        /// <remarks>
        /// <para>Forcibly stopping an instance is equivalent to a power outage. Data that is not written to the storage devices in the operating system of the instance is lost. Redeploy instances that are already in the Stopped state whenever possible.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>false</para>
        /// </summary>
        [NameInMap("ForceStop")]
        [Validation(Required=false)]
        public bool? ForceStop { get; set; }

        /// <summary>
        /// <para>The instance ID. The instance must be in the Running or Stopped state.</para>
        /// <para>This operation provides a response only to actual system events on the instance and does not provide a response to impersonation events created by invoking CreateSimulatedSystemEvents. For the system event types and states to which this operation can provide a response, see the table in the operation description. You can also invoke DescribeInstanceHistoryEvents to query the system event information of the instance.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp1azkttqpldxgted****</para>
        /// </summary>
        [NameInMap("InstanceId")]
        [Validation(Required=false)]
        public string InstanceId { get; set; }

        [NameInMap("OwnerAccount")]
        [Validation(Required=false)]
        public string OwnerAccount { get; set; }

        [NameInMap("OwnerId")]
        [Validation(Required=false)]
        public long? OwnerId { get; set; }

        [NameInMap("ResourceOwnerAccount")]
        [Validation(Required=false)]
        public string ResourceOwnerAccount { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

    }

}
