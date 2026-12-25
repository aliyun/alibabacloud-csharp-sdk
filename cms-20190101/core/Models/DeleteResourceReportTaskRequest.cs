// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Cms20190101.Models
{
    public class DeleteResourceReportTaskRequest : TeaModel {
        [NameInMap("RegionId")]
        [Validation(Required=false)]
        public string RegionId { get; set; }

        /// <summary>
        /// <para>The UUID of the resource report task to delete.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>7b5f2c8e-3a91-4d62-8e17-2c6a40f9d3b5</para>
        /// </summary>
        [NameInMap("ReportTaskUuid")]
        [Validation(Required=false)]
        public string ReportTaskUuid { get; set; }

    }

}
