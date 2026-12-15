// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ecs20140526.Models
{
    public class StartInstanceRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to only perform a dry run for this request. Valid values:</para>
        /// <list type="bullet">
        /// <item><description>true: performs a dry run without starting the instance. The system checks whether your AccessKey pair is valid, the authorization of the Resource Access Management (RAM) user, and whether the required parameters are specified. If the request fails the check, the corresponding error is returned. If the request passes the check, the DryRunOperation error code is returned.</description></item>
        /// <item><description>false: sends a Normal request. If the request passes the check, an HTTP status code of 2xx is returned and the instance is started.</description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("DryRun")]
        [Validation(Required=false)]
        public bool? DryRun { get; set; }

        /// <summary>
        /// <para>Specifies whether to recover the instance to its initial healthy state when you start the instance if a local disk fails. This parameter is applicable to instances with local disks, such as instance types in the d1, i1, or i2 instance family. Valid values:</para>
        /// <list type="bullet">
        /// <item><description><para>true: recovers the instance to its initial healthy state.</para>
        /// <remarks>
        /// <para>Warning: Data on the original local disks of the instance will be lost.</para>
        /// </remarks>
        /// </description></item>
        /// <item><description><para>false: does not perform any operations and maintains the current state.</para>
        /// </description></item>
        /// </list>
        /// <para>Default value: false.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("InitLocalDisk")]
        [Validation(Required=false)]
        public bool? InitLocalDisk { get; set; }

        /// <summary>
        /// <para>The instance ID of the instance to start.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>i-bp67acfmxazb4p****</para>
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
