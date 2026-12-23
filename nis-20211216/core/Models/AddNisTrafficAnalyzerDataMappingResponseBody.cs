// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Nis20211216.Models
{
    public class AddNisTrafficAnalyzerDataMappingResponseBody : TeaModel {
        /// <summary>
        /// <para>新建的数据源映射 ID。后续修改或移除映射时使用。</para>
        /// 
        /// <b>Example:</b>
        /// <para>dm-1234567890abcdef****</para>
        /// </summary>
        [NameInMap("MappingId")]
        [Validation(Required=false)]
        public string MappingId { get; set; }

        /// <summary>
        /// <para>数据源映射的名称。</para>
        /// 
        /// <b>Example:</b>
        /// <para>vpc-flowlog-main</para>
        /// </summary>
        [NameInMap("MappingName")]
        [Validation(Required=false)]
        public string MappingName { get; set; }

        /// <summary>
        /// <para>本次请求的 ID，用于定位调用问题。</para>
        /// 
        /// <b>Example:</b>
        /// <para>11111111-2222-3333-4444-555555555555</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>该映射关联的流量分析器 ID。</para>
        /// 
        /// <b>Example:</b>
        /// <para>nta-e821ed6cdb504a4e****</para>
        /// </summary>
        [NameInMap("TrafficAnalyzerId")]
        [Validation(Required=false)]
        public string TrafficAnalyzerId { get; set; }

    }

}
