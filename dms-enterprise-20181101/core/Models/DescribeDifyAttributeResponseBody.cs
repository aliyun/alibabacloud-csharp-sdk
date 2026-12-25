// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class DescribeDifyAttributeResponseBody : TeaModel {
        /// <summary>
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Code")]
        [Validation(Required=false)]
        public string Code { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("ErrorCode")]
        [Validation(Required=false)]
        public string ErrorCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("HttpStatusCode")]
        [Validation(Required=false)]
        public int? HttpStatusCode { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>UnknownError</para>
        /// </summary>
        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <b>Example:</b>
        /// <para>427688B8-ADFB-4C4E-9D45-EF5C1FD6E23D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("Root")]
        [Validation(Required=false)]
        public DescribeDifyAttributeResponseBodyRoot Root { get; set; }
        public class DescribeDifyAttributeResponseBodyRoot : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>DIFY</para>
            /// </summary>
            [NameInMap("AppType")]
            [Validation(Required=false)]
            public string AppType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>92748163-af62-4ca4-ad85-1****</para>
            /// </summary>
            [NameInMap("AppUuid")]
            [Validation(Required=false)]
            public string AppUuid { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>vsw-abcdefg123</para>
            /// </summary>
            [NameInMap("BackupVSwitchId")]
            [Validation(Required=false)]
            public string BackupVSwitchId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ABCD</para>
            /// </summary>
            [NameInMap("BillingInstanceId")]
            [Validation(Required=false)]
            public string BillingInstanceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>PREPAY</para>
            /// </summary>
            [NameInMap("ChargeType")]
            [Validation(Required=false)]
            public string ChargeType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Host</para>
            /// </summary>
            [NameInMap("DbManageType")]
            [Validation(Required=false)]
            public string DbManageType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>3212</para>
            /// </summary>
            [NameInMap("DbResourceId")]
            [Validation(Required=false)]
            public int? DbResourceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>dbAlias</para>
            /// </summary>
            [NameInMap("DbResourceName")]
            [Validation(Required=false)]
            public string DbResourceName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>PostgreSQL</para>
            /// </summary>
            [NameInMap("DbResourceSpec")]
            [Validation(Required=false)]
            public string DbResourceSpec { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>abc1-def2-ghi3-jkl4</para>
            /// </summary>
            [NameInMap("DifyInstanceId")]
            [Validation(Required=false)]
            public string DifyInstanceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>This is dify instance</para>
            /// </summary>
            [NameInMap("DifyInstanceName")]
            [Validation(Required=false)]
            public string DifyInstanceName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Community</para>
            /// </summary>
            [NameInMap("Edition")]
            [Validation(Required=false)]
            public string Edition { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>20251201</para>
            /// </summary>
            [NameInMap("ExpireTime")]
            [Validation(Required=false)]
            public long? ExpireTime { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>3213</para>
            /// </summary>
            [NameInMap("KvStoreResourceId")]
            [Validation(Required=false)]
            public int? KvStoreResourceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>kvAlias</para>
            /// </summary>
            [NameInMap("KvStoreResourceName")]
            [Validation(Required=false)]
            public string KvStoreResourceName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>REDIS</para>
            /// </summary>
            [NameInMap("KvStoreResourceSpec")]
            [Validation(Required=false)]
            public string KvStoreResourceSpec { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1.13.x</para>
            /// </summary>
            [NameInMap("MajorVersion")]
            [Validation(Required=false)]
            public string MajorVersion { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn-chengdu</para>
            /// </summary>
            [NameInMap("RegionId")]
            [Validation(Required=false)]
            public string RegionId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Replicas")]
            [Validation(Required=false)]
            public string Replicas { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>12CU</para>
            /// </summary>
            [NameInMap("ResourceQuota")]
            [Validation(Required=false)]
            public string ResourceQuota { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>sg-abcdefg123</para>
            /// </summary>
            [NameInMap("SecurityGroupId")]
            [Validation(Required=false)]
            public string SecurityGroupId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>DEPLOYED</para>
            /// </summary>
            [NameInMap("Status")]
            [Validation(Required=false)]
            public string Status { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ESSD</para>
            /// </summary>
            [NameInMap("StorageType")]
            [Validation(Required=false)]
            public string StorageType { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>vsw-abcdefg123</para>
            /// </summary>
            [NameInMap("VSwitchId")]
            [Validation(Required=false)]
            public string VSwitchId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>3214</para>
            /// </summary>
            [NameInMap("VectordbResourceId")]
            [Validation(Required=false)]
            public int? VectordbResourceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>vectorAlias</para>
            /// </summary>
            [NameInMap("VectordbResourceName")]
            [Validation(Required=false)]
            public string VectordbResourceName { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>ADB-PG</para>
            /// </summary>
            [NameInMap("VectordbResourceSpec")]
            [Validation(Required=false)]
            public string VectordbResourceSpec { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>vpc-abcdefg123</para>
            /// </summary>
            [NameInMap("VpcId")]
            [Validation(Required=false)]
            public string VpcId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>123456789</para>
            /// </summary>
            [NameInMap("WorkspaceId")]
            [Validation(Required=false)]
            public string WorkspaceId { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>cn-beijing-h</para>
            /// </summary>
            [NameInMap("ZoneId")]
            [Validation(Required=false)]
            public string ZoneId { get; set; }

        }

        /// <summary>
        /// <b>Example:</b>
        /// <para>true</para>
        /// </summary>
        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        [NameInMap("Tags")]
        [Validation(Required=false)]
        public List<DescribeDifyAttributeResponseBodyTags> Tags { get; set; }
        public class DescribeDifyAttributeResponseBodyTags : TeaModel {
            /// <summary>
            /// <b>Example:</b>
            /// <para>Key</para>
            /// </summary>
            [NameInMap("TagKey")]
            [Validation(Required=false)]
            public string TagKey { get; set; }

            /// <summary>
            /// <b>Example:</b>
            /// <para>Value</para>
            /// </summary>
            [NameInMap("TagValue")]
            [Validation(Required=false)]
            public string TagValue { get; set; }

        }

    }

}
