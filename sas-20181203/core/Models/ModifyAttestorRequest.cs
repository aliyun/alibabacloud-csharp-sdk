// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class ModifyAttestorRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the KMS key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>key-********</para>
        /// </summary>
        [NameInMap("KeyId")]
        [Validation(Required=false)]
        public string KeyId { get; set; }

        /// <summary>
        /// <para>The region ID of the KMS key.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("KeyRegionId")]
        [Validation(Required=false)]
        public string KeyRegionId { get; set; }

        /// <summary>
        /// <para>The ID of the KMS key version.</para>
        /// 
        /// <b>Example:</b>
        /// <para>key-****</para>
        /// </summary>
        [NameInMap("KeyVersionId")]
        [Validation(Required=false)]
        public string KeyVersionId { get; set; }

        /// <summary>
        /// <para>The name of the attester.</para>
        /// <remarks>
        /// <para>Note: This parameter is required. If it is not provided, the API returns an InvalidParam error (HTTP 400) with the error message &quot;The parameter Name should not be empty&quot;.</para>
        /// </remarks>
        /// 
        /// <b>Example:</b>
        /// <para>attestor-auto-ad5316</para>
        /// </summary>
        [NameInMap("Name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The remark.</para>
        /// 
        /// <b>Example:</b>
        /// <para>remark</para>
        /// </summary>
        [NameInMap("Remark")]
        [Validation(Required=false)]
        public string Remark { get; set; }

        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

        [NameInMap("ResourceOwnerId")]
        [Validation(Required=false)]
        public long? ResourceOwnerId { get; set; }

        /// <summary>
        /// <para>The source IP address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1.2.XX.XX</para>
        /// </summary>
        [NameInMap("SourceIp")]
        [Validation(Required=false)]
        public string SourceIp { get; set; }

    }

}
