// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.DlfNext20250310.Models
{
    public class JuiceMeta : TeaModel {
        /// <summary>
        /// <para>The catalog ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>clg-paimon-0123456789abcdef0123456789abcdef</para>
        /// </summary>
        [NameInMap("catalogId")]
        [Validation(Required=false)]
        public string CatalogId { get; set; }

        /// <summary>
        /// <para>The comment.</para>
        /// 
        /// <b>Example:</b>
        /// <para>shared training data</para>
        /// </summary>
        [NameInMap("comment")]
        [Validation(Required=false)]
        public string Comment { get; set; }

        /// <summary>
        /// <para>The creation time. UNIX timestamp in milliseconds.</para>
        /// 
        /// <b>Example:</b>
        /// <para>1704067200000</para>
        /// </summary>
        [NameInMap("createdAt")]
        [Validation(Required=false)]
        public long? CreatedAt { get; set; }

        /// <summary>
        /// <para>The data storage directory.</para>
        /// 
        /// <b>Example:</b>
        /// <para>oss://example-bucket/db-0123.db/obj_tbl-0123</para>
        /// </summary>
        [NameInMap("location")]
        [Validation(Required=false)]
        public string Location { get; set; }

        /// <summary>
        /// <para>The file system mount address.</para>
        /// 
        /// <b>Example:</b>
        /// <para>dlf://example.com:12345/example-volume</para>
        /// </summary>
        [NameInMap("metaAddress")]
        [Validation(Required=false)]
        public string MetaAddress { get; set; }

        /// <summary>
        /// <para>The JuiceMeta instance name.</para>
        /// 
        /// <b>Example:</b>
        /// <para>fs1</para>
        /// </summary>
        [NameInMap("name")]
        [Validation(Required=false)]
        public string Name { get; set; }

        /// <summary>
        /// <para>The instance status. Valid values: CREATING, RUNNING, CREATE_FAILED, DELETING, and DELETE_FAILED.</para>
        /// 
        /// <b>Example:</b>
        /// <para>RUNNING</para>
        /// </summary>
        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        /// <summary>
        /// <para>The VPC ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-bp1example</para>
        /// </summary>
        [NameInMap("vpcId")]
        [Validation(Required=false)]
        public string VpcId { get; set; }

        /// <summary>
        /// <para>The vSwitch ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>vsw-bp1example</para>
        /// </summary>
        [NameInMap("vswitchId")]
        [Validation(Required=false)]
        public string VswitchId { get; set; }

        /// <summary>
        /// <para>The zone ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou-j</para>
        /// </summary>
        [NameInMap("zoneId")]
        [Validation(Required=false)]
        public string ZoneId { get; set; }

    }

}
