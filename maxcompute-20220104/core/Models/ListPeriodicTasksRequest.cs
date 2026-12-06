// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.MaxCompute20220104.Models
{
    public class ListPeriodicTasksRequest : TeaModel {
        [NameInMap("marker")]
        [Validation(Required=false)]
        public string Marker { get; set; }

        [NameInMap("maxItem")]
        [Validation(Required=false)]
        public int? MaxItem { get; set; }

        [NameInMap("order")]
        [Validation(Required=false)]
        public bool? Order { get; set; }

        [NameInMap("schema")]
        [Validation(Required=false)]
        public string Schema { get; set; }

        [NameInMap("sortField")]
        [Validation(Required=false)]
        public string SortField { get; set; }

        [NameInMap("status")]
        [Validation(Required=false)]
        public string Status { get; set; }

        [NameInMap("taskNamePrefix")]
        [Validation(Required=false)]
        public string TaskNamePrefix { get; set; }

    }

}
