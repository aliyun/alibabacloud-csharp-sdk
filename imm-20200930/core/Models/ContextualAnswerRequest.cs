// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Imm20200930.Models
{
    public class ContextualAnswerRequest : TeaModel {
        /// <summary>
        /// <para>The file content involved in the current Q&amp;A. Use the response of the ContextualRetrieval operation as the input parameter.</para>
        /// </summary>
        [NameInMap("Files")]
        [Validation(Required=false)]
        public List<ContextualFile> Files { get; set; }

        /// <summary>
        /// <para>The conversation history and tool calling history. The latest message is at the end (index n-1), and the oldest message is at the beginning (index 0). The messages must be in user-assistant pairs, with a total of 2*n+1 messages, and the length of the latest question cannot exceed 1,000 characters. The conversation history is limited to 100 messages.</para>
        /// <para>This parameter is required.</para>
        /// </summary>
        [NameInMap("Messages")]
        [Validation(Required=false)]
        public List<ContextualMessage> Messages { get; set; }

        /// <summary>
        /// <para>The name of the project. For more information about how to obtain the project name, see <a href="https://www.alibabacloud.com/help/en/imm/getting-started/create-a-project-1">Create a project</a>.</para>
        /// <para>This parameter is required.</para>
        /// 
        /// <b>Example:</b>
        /// <para>test-project</para>
        /// </summary>
        [NameInMap("ProjectName")]
        [Validation(Required=false)]
        public string ProjectName { get; set; }

    }

}
