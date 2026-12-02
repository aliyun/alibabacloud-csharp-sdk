// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Hdr20170925.Models
{
    public class UpdateProtectionGroupRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the storage set at the production site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ss-000000000002</para>
        /// </summary>
        [NameInMap("DrStorageSetId")]
        [Validation(Required=false)]
        public string DrStorageSetId { get; set; }

        /// <summary>
        /// <para>The ID of the protection group.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>pg-0006k0i2oc2uokiikou2</para>
        /// </summary>
        [NameInMap("GroupId")]
        [Validation(Required=false)]
        public string GroupId { get; set; }

        /// <summary>
        /// <para>The name of the protection group. The name must be 2 to 128 characters in length.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>PG-hkg-example</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The ID of the storage set at the production site.</para>
        /// 
        /// <b>Example:</b>
        /// <para>ss-000000000001</para>
        /// </summary>
        [NameInMap("ProductStorageSetId")]
        [Validation(Required=false)]
        public string ProductStorageSetId { get; set; }

        /// <summary>
        /// <para>The maximum replication bandwidth, in Mbit/s. Valid values: 80 to 640. The value must be a multiple of 8. Default value: 640.</para>
        /// 
        /// <b>Example:</b>
        /// <para>640</para>
        /// </summary>
        [NameInMap("ReplicaBandwidth")]
        [Validation(Required=false)]
        public long? ReplicaBandwidth { get; set; }

        /// <summary>
        /// <para>The expected recovery point objective (RPO) of the protection group, in seconds. Valid values: 120 to 604800. Default value: 900 for the production site.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>900</para>
        /// </summary>
        [NameInMap("Rpo")]
        [Validation(Required=false)]
        public long? Rpo { get; set; }

    }

}
