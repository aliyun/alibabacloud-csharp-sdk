// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class CreateDataQualityScanRunResponseBody : TeaModel {
        /// <summary>
        /// <para>The ID of the run record for this data quality monitoring task. You can use this ID to query the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/GetDataQualityScanRun">run details</a> and <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/GetDataQualityScanRunLog">run logs</a>.</para>
        /// 
        /// <b>Example:</b>
        /// <para>248840</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>0bc14115***159376359</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

    }

}
