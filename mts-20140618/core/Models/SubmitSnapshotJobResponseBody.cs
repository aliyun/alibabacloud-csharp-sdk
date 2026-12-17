// This file is auto-generated, don't edit it. Thanks.

using System;
using System.Collections.Generic;
using System.IO;

using Tea;

namespace AlibabaCloud.SDK.Mts20140618.Models
{
    public class SubmitSnapshotJobResponseBody : TeaModel {
        /// <summary>
        /// <para>The request ID.</para>
        /// 
        /// <b>Example:</b>
        /// <para>19B6D8C5-A5DD-467A-B435-29D393C71E2D</para>
        /// </summary>
        [NameInMap("RequestId")]
        [Validation(Required=false)]
        public string RequestId { get; set; }

        /// <summary>
        /// <para>The snapshot job.</para>
        /// </summary>
        [NameInMap("SnapshotJob")]
        [Validation(Required=false)]
        public SubmitSnapshotJobResponseBodySnapshotJob SnapshotJob { get; set; }
        public class SubmitSnapshotJobResponseBodySnapshotJob : TeaModel {
            /// <summary>
            /// <para>The error code returned when the snapshot job fails. This parameter is not returned if the job is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>ResourceContentBad</para>
            /// </summary>
            [NameInMap("Code")]
            [Validation(Required=false)]
            public string Code { get; set; }

            /// <summary>
            /// <para>The number of captured snapshots.</para>
            /// 
            /// <b>Example:</b>
            /// <para>1</para>
            /// </summary>
            [NameInMap("Count")]
            [Validation(Required=false)]
            public string Count { get; set; }

            /// <summary>
            /// <para>The time when the job was created. The time is displayed in UTC and follows the ISO 8601 standard in the YYYY-MM-DDTHH:mm:ssZ format.</para>
            /// 
            /// <b>Example:</b>
            /// <para>2021-05-19T03:11:48Z</para>
            /// </summary>
            [NameInMap("CreationTime")]
            [Validation(Required=false)]
            public string CreationTime { get; set; }

            /// <summary>
            /// <para>The snapshot job ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>f4e3b9ba9f3840c39d6e288056f0****</para>
            /// </summary>
            [NameInMap("Id")]
            [Validation(Required=false)]
            public string Id { get; set; }

            /// <summary>
            /// <para>The job input.</para>
            /// </summary>
            [NameInMap("Input")]
            [Validation(Required=false)]
            public SubmitSnapshotJobResponseBodySnapshotJobInput Input { get; set; }
            public class SubmitSnapshotJobResponseBodySnapshotJobInput : TeaModel {
                /// <summary>
                /// <para>The OSS bucket where the input file is stored.</para>
                /// 
                /// <b>Example:</b>
                /// <para>example</para>
                /// </summary>
                [NameInMap("Bucket")]
                [Validation(Required=false)]
                public string Bucket { get; set; }

                /// <summary>
                /// <para>The data center where the input OSS bucket resides (OSS location).</para>
                /// 
                /// <b>Example:</b>
                /// <para>example-location&quot;</para>
                /// </summary>
                [NameInMap("Location")]
                [Validation(Required=false)]
                public string Location { get; set; }

                /// <summary>
                /// <para>The input file (OSS object).</para>
                /// 
                /// <b>Example:</b>
                /// <para>example.flv</para>
                /// </summary>
                [NameInMap("Object")]
                [Validation(Required=false)]
                public string Object { get; set; }

                /// <summary>
                /// <para>The ARN of the specified role. Format: acs:ram::$accountID:role/$roleName.</para>
                /// 
                /// <b>Example:</b>
                /// <para>acs:ram::1:role/testrole</para>
                /// </summary>
                [NameInMap("RoleArn")]
                [Validation(Required=false)]
                public string RoleArn { get; set; }

            }

            /// <summary>
            /// <para>The result of the MNS notification for job completion.</para>
            /// </summary>
            [NameInMap("MNSMessageResult")]
            [Validation(Required=false)]
            public SubmitSnapshotJobResponseBodySnapshotJobMNSMessageResult MNSMessageResult { get; set; }
            public class SubmitSnapshotJobResponseBodySnapshotJobMNSMessageResult : TeaModel {
                /// <summary>
                /// <para>The error code returned when the notification fails. This parameter is not returned if the notification is successful.</para>
                /// 
                /// <b>Example:</b>
                /// <para>InvalidParameter</para>
                /// </summary>
                [NameInMap("ErrorCode")]
                [Validation(Required=false)]
                public string ErrorCode { get; set; }

                /// <summary>
                /// <para>The error message returned when the notification fails. This parameter is not returned if the notification is successful.</para>
                /// 
                /// <b>Example:</b>
                /// <para>The resource operated InputFile is bad</para>
                /// </summary>
                [NameInMap("ErrorMessage")]
                [Validation(Required=false)]
                public string ErrorMessage { get; set; }

                /// <summary>
                /// <para>The message ID returned when the notification is successful. This parameter is not returned if the notification fails.</para>
                /// 
                /// <b>Example:</b>
                /// <para>799454621135656C7F815F198A76****</para>
                /// </summary>
                [NameInMap("MessageId")]
                [Validation(Required=false)]
                public string MessageId { get; set; }

            }

            /// <summary>
            /// <para>The error message returned when the snapshot job fails. This parameter is not returned if the job is successful.</para>
            /// 
            /// <b>Example:</b>
            /// <para>The resource operated InputFile is bad</para>
            /// </summary>
            [NameInMap("Message")]
            [Validation(Required=false)]
            public string Message { get; set; }

            /// <summary>
            /// <para>The MPS queue ID.</para>
            /// 
            /// <b>Example:</b>
            /// <para>dd3dae411e704030b921e52698e5****</para>
            /// </summary>
            [NameInMap("PipelineId")]
            [Validation(Required=false)]
            public string PipelineId { get; set; }

            /// <summary>
            /// <para>The snapshot configuration.</para>
            /// </summary>
            [NameInMap("SnapshotConfig")]
            [Validation(Required=false)]
            public SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfig SnapshotConfig { get; set; }
            public class SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfig : TeaModel {
                /// <summary>
                /// <para>The snapshot type. Default value: <b>normal</b>. Valid values:</para>
                /// <list type="bullet">
                /// <item><description><b>normal</b>: normal frame.</description></item>
                /// <item><description><b>intra</b>: I-frame (keyframe).</description></item>
                /// </list>
                /// <remarks>
                /// <para>If the FrameType parameter Settings in the request parameter is I-frame (keyframe), only keyframes are captured. If the specified time point is not a keyframe, the nearest keyframe is captured. Under the same snapshot rules, capturing keyframes is faster than capturing normal frames.</para>
                /// </remarks>
                /// 
                /// <b>Example:</b>
                /// <para>intra</para>
                /// </summary>
                [NameInMap("FrameType")]
                [Validation(Required=false)]
                public string FrameType { get; set; }

                /// <summary>
                /// <para>The height of the output snapshot image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("Height")]
                [Validation(Required=false)]
                public string Height { get; set; }

                /// <summary>
                /// <para>The time interval between snapshots.</para>
                /// <list type="bullet">
                /// <item><description>If this parameter is specified, sequential snapshots are taken, and the value must be greater than 0.</description></item>
                /// <item><description>Unit: seconds.</description></item>
                /// <item><description>Default value: <b>10</b>.</description></item>
                /// </list>
                /// 
                /// <b>Example:</b>
                /// <para>20</para>
                /// </summary>
                [NameInMap("Interval")]
                [Validation(Required=false)]
                public string Interval { get; set; }

                /// <summary>
                /// <para>The number of snapshots. If this parameter is specified, sequential snapshots are taken.</para>
                /// 
                /// <b>Example:</b>
                /// <para>10</para>
                /// </summary>
                [NameInMap("Num")]
                [Validation(Required=false)]
                public string Num { get; set; }

                /// <summary>
                /// <para>The OSS configuration for the snapshot output.</para>
                /// </summary>
                [NameInMap("OutputFile")]
                [Validation(Required=false)]
                public SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfigOutputFile OutputFile { get; set; }
                public class SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfigOutputFile : TeaModel {
                    /// <summary>
                    /// <para>The OSS bucket where the output file is stored.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example</para>
                    /// </summary>
                    [NameInMap("Bucket")]
                    [Validation(Required=false)]
                    public string Bucket { get; set; }

                    /// <summary>
                    /// <para>The data center where the output OSS bucket resides (OSS location).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example-location</para>
                    /// </summary>
                    [NameInMap("Location")]
                    [Validation(Required=false)]
                    public string Location { get; set; }

                    /// <summary>
                    /// <para>The output file (OSS object).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>test.png</para>
                    /// </summary>
                    [NameInMap("Object")]
                    [Validation(Required=false)]
                    public string Object { get; set; }

                    /// <summary>
                    /// <para>The ARN of the specified role. Format: acs:ram::$accountID:role/$roleName.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>acs:ram::1:role/testrole</para>
                    /// </summary>
                    [NameInMap("RoleArn")]
                    [Validation(Required=false)]
                    public string RoleArn { get; set; }

                }

                /// <summary>
                /// <para>The image sprite configuration.</para>
                /// </summary>
                [NameInMap("TileOut")]
                [Validation(Required=false)]
                public SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfigTileOut TileOut { get; set; }
                public class SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfigTileOut : TeaModel {
                    /// <summary>
                    /// <para>The height of a single image. Default value: the height of the snapshot output resolution.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("CellHeight")]
                    [Validation(Required=false)]
                    public string CellHeight { get; set; }

                    /// <summary>
                    /// <para>The step size for selecting a single image.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>3</para>
                    /// </summary>
                    [NameInMap("CellSelStep")]
                    [Validation(Required=false)]
                    public string CellSelStep { get; set; }

                    /// <summary>
                    /// <para>The width of a single image. Default value: the width of the snapshot output resolution.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>100</para>
                    /// </summary>
                    [NameInMap("CellWidth")]
                    [Validation(Required=false)]
                    public string CellWidth { get; set; }

                    /// <summary>
                    /// <para>The background color.</para>
                    /// <list type="bullet">
                    /// <item><description>Default value: <b>black</b>.</description></item>
                    /// <item><description>Valid values: <b>color keyword</b> and <b>random</b>.</description></item>
                    /// </list>
                    /// <remarks>
                    /// <para>A color keyword supports three formats. For example, black can be specified as Black, black, or #000000.</para>
                    /// </remarks>
                    /// 
                    /// <b>Example:</b>
                    /// <para>black</para>
                    /// </summary>
                    [NameInMap("Color")]
                    [Validation(Required=false)]
                    public string Color { get; set; }

                    /// <summary>
                    /// <para>The number of columns in the image sprite. Default value: <b>10</b>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("Columns")]
                    [Validation(Required=false)]
                    public string Columns { get; set; }

                    /// <summary>
                    /// <para>Specifies whether to retain the single images. Valid values:</para>
                    /// <list type="bullet">
                    /// <item><description><para><b>true</b>: Retains the single images.</para>
                    /// </description></item>
                    /// <item><description><para><b>false</b>: Does not retain the single images.</para>
                    /// </description></item>
                    /// <item><description><para>Default value: <b>true</b>.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>false</para>
                    /// </summary>
                    [NameInMap("IsKeepCellPic")]
                    [Validation(Required=false)]
                    public string IsKeepCellPic { get; set; }

                    /// <summary>
                    /// <para>The number of rows in the image sprite. Default value: <b>10</b>.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>10</para>
                    /// </summary>
                    [NameInMap("Lines")]
                    [Validation(Required=false)]
                    public string Lines { get; set; }

                    /// <summary>
                    /// <para>The width of the outer frame.</para>
                    /// <list type="bullet">
                    /// <item><description><para>Default value: <b>0</b>.</para>
                    /// </description></item>
                    /// <item><description><para>Unit: pixels.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>5</para>
                    /// </summary>
                    [NameInMap("Margin")]
                    [Validation(Required=false)]
                    public string Margin { get; set; }

                    /// <summary>
                    /// <para>The spacing between images.</para>
                    /// <list type="bullet">
                    /// <item><description><para>Default value: <b>0</b>.</para>
                    /// </description></item>
                    /// <item><description><para>Unit: pixels.</para>
                    /// </description></item>
                    /// </list>
                    /// 
                    /// <b>Example:</b>
                    /// <para>0</para>
                    /// </summary>
                    [NameInMap("Padding")]
                    [Validation(Required=false)]
                    public string Padding { get; set; }

                }

                /// <summary>
                /// <para>The OSS configuration for the output image sprite.</para>
                /// </summary>
                [NameInMap("TileOutputFile")]
                [Validation(Required=false)]
                public SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfigTileOutputFile TileOutputFile { get; set; }
                public class SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfigTileOutputFile : TeaModel {
                    /// <summary>
                    /// <para>The OSS bucket where the output file is stored.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example</para>
                    /// </summary>
                    [NameInMap("Bucket")]
                    [Validation(Required=false)]
                    public string Bucket { get; set; }

                    /// <summary>
                    /// <para>The data center where the output OSS bucket resides (OSS location).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example-location</para>
                    /// </summary>
                    [NameInMap("Location")]
                    [Validation(Required=false)]
                    public string Location { get; set; }

                    /// <summary>
                    /// <para>The output file (OSS object).</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>example.png</para>
                    /// </summary>
                    [NameInMap("Object")]
                    [Validation(Required=false)]
                    public string Object { get; set; }

                    /// <summary>
                    /// <para>The ARN of the specified role. Format: acs:ram::$accountID:role/$roleName.</para>
                    /// 
                    /// <b>Example:</b>
                    /// <para>acs:ram::1:role/testrole</para>
                    /// </summary>
                    [NameInMap("RoleArn")]
                    [Validation(Required=false)]
                    public string RoleArn { get; set; }

                }

                /// <summary>
                /// <para>The start time of the snapshot. Unit: milliseconds.</para>
                /// 
                /// <b>Example:</b>
                /// <para>5</para>
                /// </summary>
                [NameInMap("Time")]
                [Validation(Required=false)]
                public string Time { get; set; }

                /// <summary>
                /// <b>Example:</b>
                /// <para>[10050, 50000, 110000, 1000500, 1100500]</para>
                /// </summary>
                [NameInMap("TimeArray")]
                [Validation(Required=false)]
                public SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfigTimeArray TimeArray { get; set; }
                public class SubmitSnapshotJobResponseBodySnapshotJobSnapshotConfigTimeArray : TeaModel {
                    [NameInMap("TimePointList")]
                    [Validation(Required=false)]
                    public List<long?> TimePointList { get; set; }

                }

                /// <summary>
                /// <para>The width of the output snapshot image.</para>
                /// 
                /// <b>Example:</b>
                /// <para>8</para>
                /// </summary>
                [NameInMap("Width")]
                [Validation(Required=false)]
                public string Width { get; set; }

            }

            /// <summary>
            /// <para>The snapshot status. Valid values:</para>
            /// <list type="bullet">
            /// <item><description><para><b>Submitted</b>: The job is submitted.</para>
            /// </description></item>
            /// <item><description><para><b>Snapshoting</b>: The snapshot is being taken.</para>
            /// </description></item>
            /// <item><description><para><b>Success</b>: The snapshot job is successful.</para>
            /// </description></item>
            /// <item><description><para><b>Fail</b>: The snapshot job fails.</para>
            /// </description></item>
            /// </list>
            /// 
            /// <b>Example:</b>
            /// <para>Snapshoting</para>
            /// </summary>
            [NameInMap("State")]
            [Validation(Required=false)]
            public string State { get; set; }

            /// <summary>
            /// <para>The number of images in the image sprite.</para>
            /// 
            /// <b>Example:</b>
            /// <para>5</para>
            /// </summary>
            [NameInMap("TileCount")]
            [Validation(Required=false)]
            public string TileCount { get; set; }

            /// <summary>
            /// <para>The custom user data.</para>
            /// 
            /// <b>Example:</b>
            /// <para>testid-001</para>
            /// </summary>
            [NameInMap("UserData")]
            [Validation(Required=false)]
            public string UserData { get; set; }

        }

    }

}
