// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetDataQualityScanRunLogRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data quality monitoring run record. This parameter is required. You can obtain the ID from the <c>PageInfo.DataQualityScanRuns[].Id</c> field in the response of the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataQualityScanRuns">ListDataQualityScanRuns</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The starting position of the log, which is the offset relative to the beginning of the file, in bytes. Each query returns a maximum of 512 KB of content.</para>
        /// 
        /// <b>Example:</b>
        /// <para>200</para>
        /// </summary>
        [NameInMap("Offset")]
        [Validation(Required=false)]
        public long? Offset { get; set; }

    }

}
