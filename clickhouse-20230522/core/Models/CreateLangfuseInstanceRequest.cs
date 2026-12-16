// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Clickhouse20230522.Models
{
    public class CreateLangfuseInstanceRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the ApsaraDB for ClickHouse instance. Both Community Edition and Enterprise Edition are supported.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cc-****</para>
        /// </summary>
        [NameInMap("ClickHouseInstanceId")]
        [Validation(Required=false)]
        public string ClickHouseInstanceId { get; set; }

        /// <summary>
        /// <para>The type of the ApsaraDB for ClickHouse instance. Both Community Edition and Enterprise Edition are supported.</para>
        /// 
        /// <b>Example:</b>
        /// <para>enterprise</para>
        /// </summary>
        [NameInMap("ClickHouseInstanceType")]
        [Validation(Required=false)]
        public string ClickHouseInstanceType { get; set; }

        /// <summary>
        /// <para>The idempotence parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>E3872AD5-EC4A-45F8-B445-F*******</para>
        /// </summary>
        [NameInMap("ClientToken")]
        [Validation(Required=false)]
        public string ClientToken { get; set; }

        /// <summary>
        /// <para>The region ID.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>cn-hangzhou</para>
        /// </summary>
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

    }

}
