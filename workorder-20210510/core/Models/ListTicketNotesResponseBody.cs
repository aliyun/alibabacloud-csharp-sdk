// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Workorder20210510.Models
{
    public class ListTicketNotesResponseBody : TeaModel {
        [NameInMap("Code")]
        [Validation(Required=false)]
        public int? Code { get; set; }

        [NameInMap("Data")]
        [Validation(Required=false)]
        public List<ListTicketNotesResponseBodyData> Data { get; set; }
        public class ListTicketNotesResponseBodyData : TeaModel {
            [NameInMap("CreateTime")]
            [Validation(Required=false)]
            public long? CreateTime { get; set; }

            [NameInMap("DataInfo")]
            [Validation(Required=false)]
            public ListTicketNotesResponseBodyDataDataInfo DataInfo { get; set; }
            public class ListTicketNotesResponseBodyDataDataInfo : TeaModel {
                [NameInMap("Content")]
                [Validation(Required=false)]
                public string Content { get; set; }

                [NameInMap("Schema")]
                [Validation(Required=false)]
                public string Schema { get; set; }

            }

            [NameInMap("DialogId")]
            [Validation(Required=false)]
            public long? DialogId { get; set; }

            [NameInMap("Status")]
            [Validation(Required=false)]
            public int? Status { get; set; }

            [NameInMap("Tip")]
            [Validation(Required=false)]
            public string Tip { get; set; }

            [NameInMap("Type")]
            [Validation(Required=false)]
            public int? Type { get; set; }

            [NameInMap("UserInfo")]
            [Validation(Required=false)]
            public ListTicketNotesResponseBodyDataUserInfo UserInfo { get; set; }
            public class ListTicketNotesResponseBodyDataUserInfo : TeaModel {
                [NameInMap("Role")]
                [Validation(Required=false)]
                public int? Role { get; set; }

                [NameInMap("UserName")]
                [Validation(Required=false)]
                public string UserName { get; set; }

            }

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
