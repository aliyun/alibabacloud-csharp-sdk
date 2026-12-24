// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Sas20181203.Models
{
    public class BatchCreateMaliciousNoteRequest : TeaModel {
        /// <summary>
        /// <para>The batch list.</para>
        /// </summary>
        [NameInMap("ImageMaliciousFileList")]
        [Validation(Required=false)]
        public List<BatchCreateMaliciousNoteRequestImageMaliciousFileList> ImageMaliciousFileList { get; set; }
        public class BatchCreateMaliciousNoteRequestImageMaliciousFileList : TeaModel {
            /// <summary>
            /// <para>The ID of the alert. You can call the <a href="~~DescribeSuspEvents~~">DescribeSuspEvents</a> operation to query the ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("EventId")]
            [Validation(Required=false)]
            public long? EventId { get; set; }

            /// <summary>
            /// <para>The note.</para>
            /// 
            /// <b>Example:</b>
            /// <para>Malware sample</para>
            /// </summary>
            [NameInMap("Note")]
            [Validation(Required=false)]
            public string Note { get; set; }

        }

        /// <summary>
        /// <para>The ID of the member accounts in the resource folder. The member accounts are Alibaba Cloud accounts. You can invoke the <a href="~~DescribeMonitorAccounts~~">DescribeMonitorAccounts</a> operation to obtain this parameter.</para>
        /// 
        /// <b>Example:</b>
        /// <para>127608589417****</para>
        /// </summary>
        [NameInMap("ResourceDirectoryAccountId")]
        [Validation(Required=false)]
        public long? ResourceDirectoryAccountId { get; set; }

    }

}
