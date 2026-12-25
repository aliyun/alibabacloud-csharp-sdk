// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cloud_siem20241212.Models
{
    public class GetRemoteConfigRequest : TeaModel {
        /// <summary>
        /// <para>The language of the returned message. Set the value to zh for Chinese or en for English. Explicitly specify this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>zh</para>
        /// </summary>
        [NameInMap("Lang")]
        [Validation(Required=false)]
        public string Lang { get; set; }

        /// <summary>
        /// <para>The region where the data management center of Cloud Threat Detection and Response (CTDR) is located. Use cn-hangzhou for the Chinese mainland and ap-southeast-1 for regions outside China.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The resource query conditions in the format of a JSON object string. When you query oss_buckets, use regionId to specify the OSS region. You can omit this parameter when you query oss_regions. When you query kafka_topics or s3_buckets, use secretId to specify the ID of the configured credential.</para>
        /// 
        /// <b>Example:</b>
        /// <para>{&quot;regionId&quot;:&quot;cn-hangzhou&quot;}</para>
        /// </summary>
        [NameInMap("RemoteConfigParameter")]
        [Validation(Required=false)]
        public string RemoteConfigParameter { get; set; }

        /// <summary>
        /// <para>The type of resource to query. For example, oss_regions queries OSS regions, oss_buckets queries OSS buckets, kafka_topics queries Kafka topics, and s3_buckets queries Amazon S3 buckets.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss_buckets</para>
        /// </summary>
        [NameInMap("RemoteConfigType")]
        [Validation(Required=false)]
        public string RemoteConfigType { get; set; }

        /// <summary>
        /// <para>The UID of the member account specified when the administrator switches to the member account view.</para>
        /// 
        /// <b>Example:</b>
        /// <para>113091674488****</para>
        /// </summary>
        [NameInMap("RoleFor")]
        [Validation(Required=false)]
        public long? RoleFor { get; set; }

    }

}
