// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Ververica20220718.Models
{
    public class AsyncDraftValidateResult : TeaModel {
        /// <summary>
        /// <para>The detailed results of the deep check for the job draft.</para>
        /// </summary>
        [NameInMap("draftValidationDetail")]
        [Validation(Required=false)]
        public DraftValidationDetail DraftValidationDetail { get; set; }

        /// <summary>
        /// <para>The result message of the deep check for the job draft.</para>
        /// 
        /// <b>Example:</b>
        /// <para>Validation error: SQL validate failed</para>
        /// </summary>
        [NameInMap("message")]
        [Validation(Required=false)]
        public string Message { get; set; }

        /// <summary>
        /// <para>Indicates whether the deep check for the job draft was successful.</para>
        /// </summary>
        [NameInMap("success")]
        [Validation(Required=false)]
        public bool? Success { get; set; }

        /// <summary>
        /// <para>The status of the asynchronous check task.</para>
        /// 
        /// <b>Example:</b>
        /// <para>FINISHED</para>
        /// </summary>
        [NameInMap("ticketStatus")]
        [Validation(Required=false)]
        public string TicketStatus { get; set; }

    }

}
