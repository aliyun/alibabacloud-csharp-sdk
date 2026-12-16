// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dataworks_public20240518.Models
{
    public class GetDataQualityScanRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the data quality scan. You can obtain the ID from the PageInfo.DataQualityScans[].Id parameter returned by the <a href="https://api.aliyun.com/document/dataworks-public/2024-05-18/ListDataQualityScans">ListDataQualityScans</a> operation.</para>
        /// 
        /// <b>Example:</b>
        /// <para>10001</para>
        /// </summary>
        [NameInMap("Id")]
        [Validation(Required=false)]
        public long? Id { get; set; }

    }

}
