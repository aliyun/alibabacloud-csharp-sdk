// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sls20201230.Models
{
    public class UpdateLogStoreEncryptionRequest : TeaModel {
        /// <summary>
        /// <para>Specifies whether to enable log encryption.
        /// After the encryption configuration is updated, subsequent update requests only allow you to change whether log encryption is enabled. You cannot modify the encryptType and userCmkInfo parameters.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("enable")]
        [Validation(Required=false)]
        public bool? Enable { get; set; }

        /// <summary>
        /// <para>The encryption algorithm type. Valid values: default, m4, sm4_ecb, sm4_cbc, sm4_gcm, aes_ecb, aes_cbc, aes_cfb, aes_ofb, and aes_gcm.</para>
        /// 
        /// <b>Example:</b>
        /// <para>default</para>
        /// </summary>
        [NameInMap("encryptType")]
        [Validation(Required=false)]
        public string EncryptType { get; set; }

        /// <summary>
        /// <para>Optional. Specify this parameter when you use Bring Your Own Key (BYOK) for encryption. You do not need to specify this parameter when you use the service key provided by Simple Log Service for encryption.</para>
        /// </summary>
        [NameInMap("userCmkInfo")]
        [Validation(Required=false)]
        public UpdateLogStoreEncryptionRequestUserCmkInfo UserCmkInfo { get; set; }
        public class UpdateLogStoreEncryptionRequestUserCmkInfo : TeaModel {
            /// <summary>
            /// <para>The ID of the CMK for BYOK. You can create a CMK in KMS. The region of the CMK must be the same as the endpoint of Simple Log Service.</para>
            /// 
            /// <b>Example:</b>
            /// <para>f5136b95-2420-ab31-xxxxxxxxx</para>
            /// </summary>
            [NameInMap("keyId")]
            [Validation(Required=false)]
            public string KeyId { get; set; }

            /// <summary>
            /// <para>The region ID. Example: cn-hangzhou.</para>
            /// 
            /// <b>Example:</b>
            /// <para>cn-hangzhou</para>
            /// </summary>
            [NameInMap("regionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <para>The ARN of the RAM role. Format: acs:ram::12344***:role/xxxxx. To use BYOK encryption, you must create a RAM role and grant the AliyunKMSReadOnlyAccess and AliyunKMSCryptoUserAccess permissions to the role. You must also grant the PassRole permission on the RAM role to the API caller.</para>
            /// 
            /// <b>Example:</b>
            /// <para>acs:ram::12344***:role/xxxxx</para>
            /// </summary>
            [NameInMap("roleArn")]
            [Validation(Required=false)]
            public string RoleArn { get; set; }

        }

    }

}
