// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Dms_enterprise20181101.Models
{
    public class GetInventoryExportTaskStatusRequest : TeaModel {
        /// <summary>
        /// <para>The ID of the asynchronous export task, which is returned by AsyncExportInventoryKnowledge or AsyncExportInventoryAsset.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>501</para>
        /// </summary>
        [NameInMap("ExportTaskId")]
        [Validation(Required=false)]
        public long? ExportTaskId { get; set; }

    }

}
