// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Workorder20210510.Models
{
    public class ListProductsResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListProductsResponseBodyData> Data { get; set; }
        public class ListProductsResponseBodyData : TeaModel {
            [NameInMap("OrderNumber")]
            [Validation(Required=false)]
            public int? OrderNumber { get; set; }

            [NameInMap("Roots")]
            [Validation(Required=false)]
            public List<ListProductsResponseBodyDataRoots> Roots { get; set; }
            public class ListProductsResponseBodyDataRoots : TeaModel {
                [NameInMap("CategoryId")]
                [Validation(Required=false)]
                public long? CategoryId { get; set; }

                [NameInMap("CategoryName")]
                [Validation(Required=false)]
                public string CategoryName { get; set; }

            }

            [NameInMap("TopCategoryId")]
            [Validation(Required=false)]
            public long? TopCategoryId { get; set; }

            [NameInMap("TopCategoryName")]
            [Validation(Required=false)]
            public string TopCategoryName { get; set; }

        }

        [NameInMap("Message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        [NameInMap("Success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

    }

}
